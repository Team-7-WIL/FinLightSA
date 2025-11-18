using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IBusinessService _businessService;

    public DashboardController(IBusinessService businessService)
    {
        _businessService = businessService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());

    [HttpGet("summary")]
    public async Task<IActionResult> GetFinancialSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var summary = await _businessService.GetFinancialSummaryAsync(GetBusinessId(), startDate, endDate);
        return Ok(summary);
    }
}