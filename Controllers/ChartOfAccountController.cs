using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ChartOfAccountController : ControllerBase
{
    private readonly IChartOfAccountService _chartOfAccountService;
    private readonly IAuditService _auditService;

    public ChartOfAccountController(IChartOfAccountService chartOfAccountService, IAuditService auditService)
    {
        _chartOfAccountService = chartOfAccountService;
        _auditService = auditService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateChartOfAccountDto dto)
    {
        var account = await _chartOfAccountService.CreateAccountAsync(GetBusinessId(), dto);
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "CREATE", "ChartOfAccount", account.Id);
        return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAccount(Guid id)
    {
        var account = await _chartOfAccountService.GetAccountAsync(id, GetBusinessId());
        if (account == null) return NotFound();
        return Ok(account);
    }

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _chartOfAccountService.GetBusinessChartOfAccountsAsync(GetBusinessId());
        return Ok(accounts);
    }

    [HttpGet("type/{type}")]
    public async Task<IActionResult> GetAccountsByType(string type)
    {
        var accounts = await _chartOfAccountService.GetAccountsByTypeAsync(GetBusinessId(), type);
        return Ok(accounts);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] CreateChartOfAccountDto dto)
    {
        var account = await _chartOfAccountService.UpdateAccountAsync(id, GetBusinessId(), dto);
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "UPDATE", "ChartOfAccount", id);
        return Ok(account);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateAccount(Guid id)
    {
        await _chartOfAccountService.DeactivateAccountAsync(id, GetBusinessId());
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "DELETE", "ChartOfAccount", id);
        return NoContent();
    }

    [HttpGet("{id}/balance")]
    public async Task<IActionResult> GetAccountBalance(Guid id)
    {
        var balance = await _chartOfAccountService.GetAccountBalanceAsync(id, GetBusinessId());
        if (balance == null) return NotFound();
        return Ok(balance);
    }

    [HttpGet("trial-balance")]
    public async Task<IActionResult> GetTrialBalance([FromQuery] DateTime? asOfDate)
    {
        var trialBalance = await _chartOfAccountService.GetTrialBalanceAsync(GetBusinessId(), asOfDate);
        return Ok(trialBalance);
    }

    [HttpPost("seed-defaults")]
    public async Task<IActionResult> SeedDefaultAccounts()
    {
        await _chartOfAccountService.SeedDefaultChartOfAccountsAsync(GetBusinessId());
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "CREATE", "ChartOfAccount", null, "Seeded default accounts");
        return Ok(new { Message = "Default chart of accounts created successfully" });
    }
}