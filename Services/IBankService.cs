using FinLightSA.Models;
using Microsoft.AspNetCore.Http;

namespace FinLightSA.Services;

public interface IBankService
{
    Task<BankStatement> UploadBankStatementAsync(Guid businessId, Guid userId, IFormFile statementFile);
    Task<List<BankTransaction>> GetTransactionsAsync(Guid businessId);
}