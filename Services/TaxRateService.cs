using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class TaxRateService : ITaxRateService
{
    private readonly ISupabaseService _supabase;

    public TaxRateService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<TaxRate> CreateTaxRateAsync(Guid businessId, CreateTaxRateDto dto)
    {
        var taxRate = new TaxRate
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            Name = dto.Name,
            Rate = dto.Rate,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("tax_rates", taxRate);
    }

    public async Task<TaxRate?> GetTaxRateAsync(Guid taxRateId, Guid businessId)
    {
        var taxRate = await _supabase.GetAsync<TaxRate>("tax_rates", "id", taxRateId);
        if (taxRate == null || taxRate.BusinessId != businessId) return null;
        return taxRate;
    }

    public async Task<List<TaxRate>> GetBusinessTaxRatesAsync(Guid businessId)
    {
        return await _supabase.GetAllAsync<TaxRate>("tax_rates", 
            new Dictionary<string, object> { ["business_id"] = businessId });
    }

    public async Task<TaxRate> UpdateTaxRateAsync(Guid taxRateId, Guid businessId, CreateTaxRateDto dto)
    {
        var taxRate = await GetTaxRateAsync(taxRateId, businessId);
        if (taxRate == null) throw new KeyNotFoundException("Tax rate not found");

        taxRate.Name = dto.Name;
        taxRate.Rate = dto.Rate;

        return await _supabase.UpdateAsync("tax_rates", "id", taxRateId, taxRate);
    }

    public async Task DeleteTaxRateAsync(Guid taxRateId, Guid businessId)
    {
        var taxRate = await GetTaxRateAsync(taxRateId, businessId);
        if (taxRate == null) throw new KeyNotFoundException("Tax rate not found");

        await _supabase.DeleteAsync("tax_rates", "id", taxRateId);
    }
}