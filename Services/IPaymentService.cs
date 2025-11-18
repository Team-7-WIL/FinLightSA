using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IPaymentService
{
    Task<Payment> RecordPaymentAsync(Guid businessId, Guid userId, CreatePaymentDto dto);
    Task<Payment?> GetPaymentAsync(Guid paymentId, Guid businessId);
    Task<List<Payment>> GetBusinessPaymentsAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
    Task<List<Payment>> GetCustomerPaymentsAsync(Guid customerId, Guid businessId);
}