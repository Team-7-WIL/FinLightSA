using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface ITaxRateService
{
    Task<TaxRate> CreateTaxRateAsync(Guid businessId, CreateTaxRateDto dto);
    Task<TaxRate?> GetTaxRateAsync(Guid taxRateId, Guid businessId);
    Task<List<TaxRate>> GetBusinessTaxRatesAsync(Guid businessId);
    Task<TaxRate> UpdateTaxRateAsync(Guid taxRateId, Guid businessId, CreateTaxRateDto dto);
    Task DeleteTaxRateAsync(Guid taxRateId, Guid businessId);
}