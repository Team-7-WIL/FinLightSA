using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class CustomerService : ICustomerService
{
    private readonly ISupabaseService _supabase;

    public CustomerService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<Customer> CreateCustomerAsync(Guid businessId, CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("customers", customer);
    }

    public async Task<Customer?> GetCustomerAsync(Guid customerId, Guid businessId)
    {
        var customer = await _supabase.GetAsync<Customer>("customers", "id", customerId);
        if (customer == null || customer.BusinessId != businessId) return null;
        return customer;
    }

    public async Task<List<Customer>> GetBusinessCustomersAsync(Guid businessId)
    {
        return await _supabase.GetAllAsync<Customer>("customers", new Dictionary<string, object> { ["business_id"] = businessId });
    }

    public async Task<Customer> UpdateCustomerAsync(Guid customerId, Guid businessId, CreateCustomerDto dto)
    {
        var customer = await GetCustomerAsync(customerId, businessId);
        if (customer == null) throw new KeyNotFoundException("Customer not found");

        customer.Name = dto.Name;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;

        return await _supabase.UpdateAsync("customers", "id", customerId, customer);
    }

    public async Task DeleteCustomerAsync(Guid customerId, Guid businessId)
    {
        var customer = await GetCustomerAsync(customerId, businessId);
        if (customer == null) throw new KeyNotFoundException("Customer not found");

        await _supabase.DeleteAsync("customers", "id", customerId);
    }
}