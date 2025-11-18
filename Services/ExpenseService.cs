using Microsoft.AspNetCore.Http;
// Add this using directive to alias the interface if needed
using IFormFile = Microsoft.AspNetCore.Http.IFormFile;
using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class ExpenseService : IExpenseService
{
    private readonly ISupabaseService _supabase;
    private readonly IOCRService _ocrService;
    private readonly IStorageService _storageService;
    private readonly IAICategoryService _aiCategory;

    public ExpenseService(ISupabaseService supabase, IOCRService ocrService, IStorageService storageService, IAICategoryService aiCategory)
    {
        _supabase = supabase;
        _ocrService = ocrService;
        _storageService = storageService;
        _aiCategory = aiCategory;
    }

    public async Task<Expense> CreateExpenseAsync(Guid businessId, Guid userId, CreateExpenseDto dto)
    {
        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            UserId = userId,
            Category = dto.Category,
            Amount = dto.Amount,
            Date = dto.Date,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("expenses", expense);
    }

    public async Task<Expense> CreateExpenseFromReceiptAsync(Guid businessId, Guid userId, IFormFile receipt, string? notes)
    {
        // Upload receipt to storage
        var receiptUrl = await _storageService.UploadFileAsync(receipt, $"receipts/{businessId}");
        
        // Extract data via OCR
        var ocrResult = await _ocrService.ExtractReceiptDataAsync(receipt);
        
        // Categorize using AI
        var category = await _aiCategory.PredictCategoryAsync(ocrResult.Vendor ?? "Unknown", ocrResult.Amount ?? 0);

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            UserId = userId,
            Category = category,
            Amount = ocrResult.Amount ?? 0,
            Date = ocrResult.Date ?? DateTime.UtcNow,
            Notes = notes ?? $"Vendor: {ocrResult.Vendor}",
            ReceiptUrl = receiptUrl,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("expenses", expense);
    }

    public async Task<List<Expense>> GetBusinessExpensesAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var expenses = await _supabase.GetAllAsync<Expense>("expenses", new Dictionary<string, object> { ["business_id"] = businessId });
        
        if (startDate.HasValue)
            expenses = expenses.Where(e => e.Date >= startDate.Value).ToList();
        
        if (endDate.HasValue)
            expenses = expenses.Where(e => e.Date <= endDate.Value).ToList();
        
        return expenses;
    }
}