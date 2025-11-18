using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IProductService
{
    Task<Product> CreateProductAsync(Guid businessId, CreateProductDto dto);
    Task<Product?> GetProductAsync(Guid productId, Guid businessId);
    Task<List<Product>> GetBusinessProductsAsync(Guid businessId);
    Task<Product> UpdateProductAsync(Guid productId, Guid businessId, CreateProductDto dto);
    Task DeleteProductAsync(Guid productId, Guid businessId);
}