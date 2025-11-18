using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class PaymentService : IPaymentService
{
    private readonly ISupabaseService _supabase;

    public PaymentService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<Payment> RecordPaymentAsync(Guid businessId, Guid userId, CreatePaymentDto dto)
    {
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            CustomerId = dto.CustomerId,
            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,
            PaymentDate = dto.PaymentDate,
            Reference = dto.Reference,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _supabase.InsertAsync("payments", payment);
        
        // Create allocations and update invoice statuses
        foreach (var allocationDto in dto.Allocations)
        {
            var allocation = new PaymentAllocation
            {
                Id = Guid.NewGuid(),
                PaymentId = payment.Id,
                InvoiceId = allocationDto.InvoiceId,
                Amount = allocationDto.Amount,
                CreatedAt = DateTime.UtcNow
            };
            
            await _supabase.InsertAsync("payment_allocations", allocation);
            
            // Update invoice status
            var invoice = await _supabase.GetAsync<Invoice>("invoices", "id", allocationDto.InvoiceId);
            if (invoice != null)
            {
                var totalAllocated = await GetTotalAllocatedAsync(allocationDto.InvoiceId);
                
                if (totalAllocated >= invoice.Total)
                {
                    invoice.Status = "Paid";
                }
                else if (totalAllocated > 0)
                {
                    invoice.Status = "PartiallyPaid";
                }
                
                await _supabase.UpdateAsync("invoices", "id", allocationDto.InvoiceId, invoice);
            }
        }

        return payment;
    }

    private async Task<decimal> GetTotalAllocatedAsync(Guid invoiceId)
    {
        var allocations = await _supabase.GetAllAsync<PaymentAllocation>("payment_allocations", 
            new Dictionary<string, object> { ["invoice_id"] = invoiceId });
        return allocations.Sum(a => a.Amount);
    }

    public async Task<Payment?> GetPaymentAsync(Guid paymentId, Guid businessId)
    {
        var payment = await _supabase.GetAsync<Payment>("payments", "id", paymentId);
        if (payment == null || payment.BusinessId != businessId) return null;
        return payment;
    }

    public async Task<List<Payment>> GetBusinessPaymentsAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var payments = await _supabase.GetAllAsync<Payment>("payments", 
            new Dictionary<string, object> { ["business_id"] = businessId });
        
        if (startDate.HasValue)
            payments = payments.Where(p => p.PaymentDate >= startDate.Value).ToList();
        
        if (endDate.HasValue)
            payments = payments.Where(p => p.PaymentDate <= endDate.Value).ToList();
        
        return payments;
    }

    public async Task<List<Payment>> GetCustomerPaymentsAsync(Guid customerId, Guid businessId)
    {
        var payments = await _supabase.GetAllAsync<Payment>("payments", 
            new Dictionary<string, object> { ["business_id"] = businessId, ["customer_id"] = customerId });
        return payments;
    }
}