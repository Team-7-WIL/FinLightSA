using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class ChartOfAccountService : IChartOfAccountService
{
    private readonly ISupabaseService _supabase;

    public ChartOfAccountService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<ChartOfAccount> CreateAccountAsync(Guid businessId, CreateChartOfAccountDto dto)
    {
        // Validate account type
        var validTypes = new[] { "Asset", "Liability", "Equity", "Income", "Expense" };
        if (!validTypes.Contains(dto.Type))
        {
            throw new ArgumentException($"Invalid account type. Must be one of: {string.Join(", ", validTypes)}");
        }

        // Check for duplicate code
        var existing = await _supabase.GetAllAsync<ChartOfAccount>("chart_of_accounts", 
            new Dictionary<string, object> { ["business_id"] = businessId, ["code"] = dto.Code });
        
        if (existing.Any())
        {
            throw new InvalidOperationException($"Account with code '{dto.Code}' already exists");
        }

        var account = new ChartOfAccount
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            Code = dto.Code,
            Name = dto.Name,
            Type = dto.Type,
            IsActive = dto.IsActive,
            ParentId = dto.ParentId,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("chart_of_accounts", account);
    }

    public async Task<ChartOfAccount?> GetAccountAsync(Guid accountId, Guid businessId)
    {
        var account = await _supabase.GetAsync<ChartOfAccount>("chart_of_accounts", "id", accountId);
        if (account == null || account.BusinessId != businessId) return null;
        return account;
    }

    public async Task<List<ChartOfAccount>> GetBusinessChartOfAccountsAsync(Guid businessId)
    {
        return await _supabase.GetAllAsync<ChartOfAccount>("chart_of_accounts", 
            new Dictionary<string, object> { ["business_id"] = businessId });
    }

    public async Task<List<ChartOfAccount>> GetAccountsByTypeAsync(Guid businessId, string type)
    {
        var accounts = await GetBusinessChartOfAccountsAsync(businessId);
        return accounts.Where(a => a.Type == type && a.IsActive).ToList();
    }

    public async Task<ChartOfAccount> UpdateAccountAsync(Guid accountId, Guid businessId, CreateChartOfAccountDto dto)
    {
        var account = await GetAccountAsync(accountId, businessId);
        if (account == null) throw new KeyNotFoundException("Account not found");

        account.Code = dto.Code;
        account.Name = dto.Name;
        account.Type = dto.Type;
        account.IsActive = dto.IsActive;
        account.ParentId = dto.ParentId;

        return await _supabase.UpdateAsync("chart_of_accounts", "id", accountId, account);
    }

    public async Task<bool> DeactivateAccountAsync(Guid accountId, Guid businessId)
    {
        var account = await GetAccountAsync(accountId, businessId);
        if (account == null) throw new KeyNotFoundException("Account not found");

        account.IsActive = false;
        await _supabase.UpdateAsync("chart_of_accounts", "id", accountId, account);
        return true;
    }

    public async Task<AccountBalanceDto?> GetAccountBalanceAsync(Guid accountId, Guid businessId)
    {
        var account = await GetAccountAsync(accountId, businessId);
        if (account == null) return null;

        // Get all journal lines for this account
        var lines = await _supabase.GetAllAsync<JournalLine>("journal_lines", 
            new Dictionary<string, object> { ["account_id"] = accountId });

        var totalDebits = lines.Sum(l => l.Debit);
        var totalCredits = lines.Sum(l => l.Credit);
        var balance = totalDebits - totalCredits;

        return new AccountBalanceDto
        {
            AccountId = account.Id,
            Code = account.Code,
            Name = account.Name,
            Type = account.Type,
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            Balance = balance
        };
    }

    public async Task<TrialBalanceDto> GetTrialBalanceAsync(Guid businessId, DateTime? asOfDate = null)
    {
        var accounts = await GetBusinessChartOfAccountsAsync(businessId);
        var activeAccounts = accounts.Where(a => a.IsActive).ToList();

        var balances = new List<AccountBalanceDto>();
        decimal totalDebits = 0;
        decimal totalCredits = 0;

        foreach (var account in activeAccounts)
        {
            var balance = await GetAccountBalanceAsync(account.Id, businessId);
            if (balance != null)
            {
                balances.Add(balance);
                totalDebits += balance.TotalDebits;
                totalCredits += balance.TotalCredits;
            }
        }

        return new TrialBalanceDto
        {
            Accounts = balances.OrderBy(a => a.Code).ToList(),
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            GeneratedAt = DateTime.UtcNow
        };
    }

    public async Task SeedDefaultChartOfAccountsAsync(Guid businessId)
    {
        // Check if accounts already exist
        var existing = await GetBusinessChartOfAccountsAsync(businessId);
        if (existing.Any())
        {
            throw new InvalidOperationException("Chart of accounts already exists for this business");
        }

        // Use Supabase RPC function to seed default accounts
        var parameters = new Dictionary<string, object>
        {
            { "p_business_id", businessId }
        };

        await _supabase.ExecuteRpcAsync("seed_default_chart_of_accounts", parameters);
    }
}