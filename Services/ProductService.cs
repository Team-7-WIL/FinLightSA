using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class ProductService : IProductService
{
    private readonly ISupabaseService _supabase;

    public ProductService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<Product> CreateProductAsync(Guid businessId, CreateProductDto dto)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            Sku = dto.Sku,
            Name = dto.Name,
            Description = dto.Description,
            UnitPrice = dto.UnitPrice,
            IsService = dto.IsService,
            IncomeAccountId = dto.IncomeAccountId,
            CreatedAt = DateTime.UtcNow
        };

        return await _supabase.InsertAsync("products", product);
    }

    public async Task<Product?> GetProductAsync(Guid productId, Guid businessId)
    {
        var product = await _supabase.GetAsync<Product>("products", "id", productId);
        if (product == null || product.BusinessId != businessId) return null;
        return product;
    }

    public async Task<List<Product>> GetBusinessProductsAsync(Guid businessId)
    {
        return await _supabase.GetAllAsync<Product>("products", new Dictionary<string, object> { ["business_id"] = businessId });
    }

    public async Task<Product> UpdateProductAsync(Guid productId, Guid businessId, CreateProductDto dto)
    {
        var product = await GetProductAsync(productId, businessId);
        if (product == null) throw new KeyNotFoundException("Product not found");

        product.Sku = dto.Sku;
        product.Name = dto.Name;
        product.Description = dto.Description;
        product.UnitPrice = dto.UnitPrice;
        product.IsService = dto.IsService;
        product.IncomeAccountId = dto.IncomeAccountId;

        return await _supabase.UpdateAsync("products", "id", productId, product);
    }

    public async Task DeleteProductAsync(Guid productId, Guid businessId)
    {
        var product = await GetProductAsync(productId, businessId);
        if (product == null) throw new KeyNotFoundException("Product not found");

        await _supabase.DeleteAsync("products", "id", productId);
    }
}