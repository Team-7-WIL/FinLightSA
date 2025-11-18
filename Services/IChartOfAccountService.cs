using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IChartOfAccountService
{
    Task<ChartOfAccount> CreateAccountAsync(Guid businessId, CreateChartOfAccountDto dto);
    Task<ChartOfAccount?> GetAccountAsync(Guid accountId, Guid businessId);
    Task<List<ChartOfAccount>> GetBusinessChartOfAccountsAsync(Guid businessId);
    Task<List<ChartOfAccount>> GetAccountsByTypeAsync(Guid businessId, string type);
    Task<ChartOfAccount> UpdateAccountAsync(Guid accountId, Guid businessId, CreateChartOfAccountDto dto);
    Task<bool> DeactivateAccountAsync(Guid accountId, Guid businessId);
    Task<AccountBalanceDto?> GetAccountBalanceAsync(Guid accountId, Guid businessId);
    Task<TrialBalanceDto> GetTrialBalanceAsync(Guid businessId, DateTime? asOfDate = null);
    Task SeedDefaultChartOfAccountsAsync(Guid businessId);
}