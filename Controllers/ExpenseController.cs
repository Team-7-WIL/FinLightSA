using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseDto dto)
    {
        var expense = await _expenseService.CreateExpenseAsync(GetBusinessId(), GetUserId(), dto);
        return CreatedAtAction(nameof(GetExpenses), expense);
    }

    [HttpPost("upload-receipt")]
    public async Task<IActionResult> UploadReceipt([FromForm] IFormFile receipt, [FromForm] string? notes)
    {
        if (receipt == null) return BadRequest("Receipt file is required");
        
        var expense = await _expenseService.CreateExpenseFromReceiptAsync(GetBusinessId(), GetUserId(), receipt, notes);
        return CreatedAtAction(nameof(GetExpenses), expense);
    }

    [HttpGet]
    public async Task<IActionResult> GetExpenses([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var expenses = await _expenseService.GetBusinessExpensesAsync(GetBusinessId(), startDate, endDate);
        return Ok(expenses);
    }
}