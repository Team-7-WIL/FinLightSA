using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IJournalEntryService
{
    Task<JournalEntry> CreateJournalEntryAsync(Guid businessId, Guid userId, CreateJournalEntryDto dto);
    Task<JournalEntry?> GetJournalEntryAsync(Guid entryId, Guid businessId);
    Task<List<JournalEntry>> GetBusinessJournalEntriesAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
    Task<List<JournalLine>> GetAccountLedgerAsync(Guid accountId, Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
    Task ValidateJournalBalanceAsync(CreateJournalEntryDto dto);
    Task<JournalEntry> CreateJournalFromInvoiceAsync(Guid invoiceId, Guid businessId, Guid userId);
    Task<JournalEntry> CreateJournalFromPaymentAsync(Guid paymentId, Guid businessId, Guid userId);
}