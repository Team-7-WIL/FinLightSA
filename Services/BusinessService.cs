using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class BusinessService : IBusinessService
{
    private readonly ISupabaseService _supabase;

    public BusinessService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<FinancialSummaryDto> GetFinancialSummaryAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var expenses = await _supabase.GetAllAsync<Expense>("expenses", new Dictionary<string, object> { ["business_id"] = businessId });
        var invoices = await _supabase.GetAllAsync<Invoice>("invoices", new Dictionary<string, object> { ["business_id"] = businessId });

        if (startDate.HasValue)
        {
            expenses = expenses.Where(e => e.Date >= startDate.Value).ToList();
            invoices = invoices.Where(i => i.CreatedAt >= startDate.Value).ToList();
        }

        if (endDate.HasValue)
        {
            expenses = expenses.Where(e => e.Date <= endDate.Value).ToList();
            invoices = invoices.Where(i => i.CreatedAt <= endDate.Value).ToList();
        }

        var totalExpenses = expenses.Sum(e => e.Amount);
        var totalIncome = invoices.Where(i => i.Status == "Paid").Sum(i => i.Total);

        var topCategories = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategoryBreakdown
            {
                Category = g.Key,
                Amount = g.Sum(e => e.Amount),
                TransactionCount = g.Count()
            })
            .OrderByDescending(c => c.Amount)
            .Take(5)
            .ToList();

        return new FinancialSummaryDto
        {
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetCashFlow = totalIncome - totalExpenses,
            TopExpenseCategories = topCategories
        };
    }
}
