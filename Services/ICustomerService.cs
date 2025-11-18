using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface ICustomerService
{
    Task<Customer> CreateCustomerAsync(Guid businessId, CreateCustomerDto dto);
    Task<Customer?> GetCustomerAsync(Guid customerId, Guid businessId);
    Task<List<Customer>> GetBusinessCustomersAsync(Guid businessId);
    Task<Customer> UpdateCustomerAsync(Guid customerId, Guid businessId, CreateCustomerDto dto);
    Task DeleteCustomerAsync(Guid customerId, Guid businessId);
}