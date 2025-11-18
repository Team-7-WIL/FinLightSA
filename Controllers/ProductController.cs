using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        var product = await _productService.CreateProductAsync(GetBusinessId(), dto);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        var product = await _productService.GetProductAsync(id, GetBusinessId());
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productService.GetBusinessProductsAsync(GetBusinessId());
        return Ok(products);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] CreateProductDto dto)
    {
        var product = await _productService.UpdateProductAsync(id, GetBusinessId(), dto);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        await _productService.DeleteProductAsync(id, GetBusinessId());
        return NoContent();
    }
}