using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaxRateController : ControllerBase
{
    private readonly ITaxRateService _taxRateService;

    public TaxRateController(ITaxRateService taxRateService)
    {
        _taxRateService = taxRateService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> CreateTaxRate([FromBody] CreateTaxRateDto dto)
    {
        var taxRate = await _taxRateService.CreateTaxRateAsync(GetBusinessId(), dto);
        return CreatedAtAction(nameof(GetTaxRate), new { id = taxRate.Id }, taxRate);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaxRate(Guid id)
    {
        var taxRate = await _taxRateService.GetTaxRateAsync(id, GetBusinessId());
        if (taxRate == null) return NotFound();
        return Ok(taxRate);
    }

    [HttpGet]
    public async Task<IActionResult> GetTaxRates()
    {
        var taxRates = await _taxRateService.GetBusinessTaxRatesAsync(GetBusinessId());
        return Ok(taxRates);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTaxRate(Guid id, [FromBody] CreateTaxRateDto dto)
    {
        var taxRate = await _taxRateService.UpdateTaxRateAsync(id, GetBusinessId(), dto);
        return Ok(taxRate);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTaxRate(Guid id)
    {
        await _taxRateService.DeleteTaxRateAsync(id, GetBusinessId());
        return NoContent();
    }
}