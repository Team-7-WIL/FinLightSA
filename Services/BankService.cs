using Microsoft.AspNetCore.Http; // Add this using directive

using FinLightSA.Models;

namespace FinLightSA.Services;

public class BankService : IBankService
{
    private readonly ISupabaseService _supabase;
    private readonly IStorageService _storage;
    private readonly IAICategoryService _aiCategory;

    public BankService(ISupabaseService supabase, IStorageService storage, IAICategoryService aiCategory)
    {
        _supabase = supabase;
        _storage = storage;
        _aiCategory = aiCategory;
    }

    public async Task<BankStatement> UploadBankStatementAsync(Guid businessId, Guid userId, IFormFile statementFile)
    {
        var fileUrl = await _storage.UploadFileAsync(statementFile, $"statements/{businessId}");

        var statement = new BankStatement
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            FileName = statementFile.FileName,
            UploadedBy = userId,
            UploadDate = DateTime.UtcNow,
            FileUrl = fileUrl
        };

        await _supabase.InsertAsync("bank_statements", statement);
        
        // TODO: Parse statement file and create transactions
        // This would integrate with a CSV parser or bank API
        
        return statement;
    }

    public async Task<List<BankTransaction>> GetTransactionsAsync(Guid businessId)
    {
        // Get all statements for business
        var statements = await _supabase.GetAllAsync<BankStatement>("bank_statements", 
            new Dictionary<string, object> { ["business_id"] = businessId });
        
        var allTransactions = new List<BankTransaction>();
        foreach (var statement in statements)
        {
            var transactions = await _supabase.GetAllAsync<BankTransaction>("bank_transactions", 
                new Dictionary<string, object> { ["bank_statement_id"] = statement.Id });
            allTransactions.AddRange(transactions);
        }

        return allTransactions;
    }
}