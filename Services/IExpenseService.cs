using FinLightSA.Models;
using FinLightSA.Models.DTOs;
using Microsoft.AspNetCore.Http;

namespace FinLightSA.Services;

public interface IExpenseService
{
    Task<Expense> CreateExpenseAsync(Guid businessId, Guid userId, CreateExpenseDto dto);
    Task<Expense> CreateExpenseFromReceiptAsync(Guid businessId, Guid userId, IFormFile receipt, string? notes);
    Task<List<Expense>> GetBusinessExpensesAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
}