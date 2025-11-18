using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class JournalEntryService : IJournalEntryService
{
    private readonly ISupabaseService _supabase;
    private readonly IChartOfAccountService _chartOfAccountService;

    public JournalEntryService(ISupabaseService supabase, IChartOfAccountService chartOfAccountService)
    {
        _supabase = supabase;
        _chartOfAccountService = chartOfAccountService;
    }

    public async Task<JournalEntry> CreateJournalEntryAsync(Guid businessId, Guid userId, CreateJournalEntryDto dto)
    {
        // Validate journal balance
        await ValidateJournalBalanceAsync(dto);

        var entry = new JournalEntry
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            EntryDate = dto.EntryDate,
            Reference = dto.Reference,
            Memo = dto.Memo,
            SourceType = dto.SourceType,
            SourceId = dto.SourceId,
            PostedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _supabase.InsertAsync("journal_entries", entry);

        // Insert journal lines
        foreach (var lineDto in dto.Lines)
        {
            var line = new JournalLine
            {
                Id = Guid.NewGuid(),
                JournalEntryId = entry.Id,
                AccountId = lineDto.AccountId,
                Debit = lineDto.Debit,
                Credit = lineDto.Credit,
                Description = lineDto.Description
            };

            await _supabase.InsertAsync("journal_lines", line);
            entry.Lines.Add(line);
        }

        return entry;
    }

    public async Task<JournalEntry?> GetJournalEntryAsync(Guid entryId, Guid businessId)
    {
        var entry = await _supabase.GetAsync<JournalEntry>("journal_entries", "id", entryId);
        if (entry == null || entry.BusinessId != businessId) return null;

        entry.Lines = await _supabase.GetAllAsync<JournalLine>("journal_lines", 
            new Dictionary<string, object> { ["journal_entry_id"] = entryId });

        return entry;
    }

    public async Task<List<JournalEntry>> GetBusinessJournalEntriesAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var entries = await _supabase.GetAllAsync<JournalEntry>("journal_entries", 
            new Dictionary<string, object> { ["business_id"] = businessId });

        if (startDate.HasValue)
            entries = entries.Where(e => e.EntryDate >= startDate.Value).ToList();

        if (endDate.HasValue)
            entries = entries.Where(e => e.EntryDate <= endDate.Value).ToList();

        return entries.OrderByDescending(e => e.EntryDate).ToList();
    }

    public async Task<List<JournalLine>> GetAccountLedgerAsync(Guid accountId, Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var account = await _chartOfAccountService.GetAccountAsync(accountId, businessId);
        if (account == null) throw new KeyNotFoundException("Account not found");

        var lines = await _supabase.GetAllAsync<JournalLine>("journal_lines", 
            new Dictionary<string, object> { ["account_id"] = accountId });

        if (startDate.HasValue || endDate.HasValue)
        {
            var entries = await GetBusinessJournalEntriesAsync(businessId, startDate, endDate);
            var entryIds = entries.Select(e => e.Id).ToHashSet();
            lines = lines.Where(l => entryIds.Contains(l.JournalEntryId)).ToList();
        }

        return lines.OrderBy(l => l.JournalEntryId).ToList();
    }

    public async Task ValidateJournalBalanceAsync(CreateJournalEntryDto dto)
    {
        if (dto.Lines.Count < 2)
        {
            throw new InvalidOperationException("Journal entry must have at least 2 lines (1 debit, 1 credit)");
        }

        var totalDebits = dto.Lines.Sum(l => l.Debit);
        var totalCredits = dto.Lines.Sum(l => l.Credit);

        if (totalDebits != totalCredits)
        {
            throw new InvalidOperationException($"Journal entry must balance: Debits ({totalDebits:C}) != Credits ({totalCredits:C})");
        }

        // Validate that each line has either debit or credit, not both
        foreach (var line in dto.Lines)
        {
            if (line.Debit > 0 && line.Credit > 0)
            {
                throw new InvalidOperationException("Journal line cannot have both debit and credit amounts");
            }

            if (line.Debit == 0 && line.Credit == 0)
            {
                throw new InvalidOperationException("Journal line must have either debit or credit amount");
            }
        }

        await Task.CompletedTask;
    }

    public async Task<JournalEntry> CreateJournalFromInvoiceAsync(Guid invoiceId, Guid businessId, Guid userId)
    {
        var invoice = await _supabase.GetAsync<Invoice>("invoices", "id", invoiceId);
        if (invoice == null || invoice.BusinessId != businessId)
            throw new KeyNotFoundException("Invoice not found");

        // Get required accounts
        var accounts = await _chartOfAccountService.GetBusinessChartOfAccountsAsync(businessId);
        var arAccount = accounts.FirstOrDefault(a => a.Code == "1120" && a.IsActive);
        var incomeAccount = accounts.FirstOrDefault(a => a.Code == "4100" && a.IsActive);
        var vatAccount = accounts.FirstOrDefault(a => a.Code == "2120" && a.IsActive);

        if (arAccount == null || incomeAccount == null || vatAccount == null)
        {
            throw new InvalidOperationException("Required accounts not found. Please seed default chart of accounts.");
        }

        var dto = new CreateJournalEntryDto
        {
            EntryDate = invoice.IssueDate,
            Reference = invoice.Number,
            Memo = $"Invoice #{invoice.Number}",
            SourceType = "Invoice",
            SourceId = invoice.Id,
            Lines = new List<JournalLineDto>
            {
                new JournalLineDto
                {
                    AccountId = arAccount.Id,
                    Debit = invoice.Total,
                    Credit = 0,
                    Description = $"Invoice {invoice.Number} - Total"
                },
                new JournalLineDto
                {
                    AccountId = incomeAccount.Id,
                    Debit = 0,
                    Credit = invoice.Subtotal,
                    Description = $"Invoice {invoice.Number} - Revenue"
                },
                new JournalLineDto
                {
                    AccountId = vatAccount.Id,
                    Debit = 0,
                    Credit = invoice.TaxTotal,
                    Description = $"Invoice {invoice.Number} - VAT"
                }
            }
        };

        return await CreateJournalEntryAsync(businessId, userId, dto);
    }

    public async Task<JournalEntry> CreateJournalFromPaymentAsync(Guid paymentId, Guid businessId, Guid userId)
    {
        var payment = await _supabase.GetAsync<Payment>("payments", "id", paymentId);
        if (payment == null || payment.BusinessId != businessId)
            throw new KeyNotFoundException("Payment not found");

        var accounts = await _chartOfAccountService.GetBusinessChartOfAccountsAsync(businessId);
        var bankAccount = accounts.FirstOrDefault(a => a.Code == "1110" && a.IsActive);
        var arAccount = accounts.FirstOrDefault(a => a.Code == "1120" && a.IsActive);

        if (bankAccount == null || arAccount == null)
        {
            throw new InvalidOperationException("Required accounts not found.");
        }

        var dto = new CreateJournalEntryDto
        {
            EntryDate = payment.PaymentDate,
            Reference = payment.Reference,
            Memo = $"Payment received - {payment.PaymentMethod}",
            SourceType = "Payment",
            SourceId = payment.Id,
            Lines = new List<JournalLineDto>
            {
                new JournalLineDto
                {
                    AccountId = bankAccount.Id,
                    Debit = payment.Amount,
                    Credit = 0,
                    Description = $"Payment - {payment.PaymentMethod}"
                },
                new JournalLineDto
                {
                    AccountId = arAccount.Id,
                    Debit = 0,
                    Credit = payment.Amount,
                    Description = "Payment received"
                }
            }
        };

        return await CreateJournalEntryAsync(businessId, userId, dto);
    }
}