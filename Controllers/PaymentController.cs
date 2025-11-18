using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IAuditService _auditService;

    public PaymentController(IPaymentService paymentService, IAuditService auditService)
    {
        _paymentService = paymentService;
        _auditService = auditService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> RecordPayment([FromBody] CreatePaymentDto dto)
    {
        var payment = await _paymentService.RecordPaymentAsync(GetBusinessId(), GetUserId(), dto);
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "CREATE", "Payment", payment.Id);
        return CreatedAtAction(nameof(GetPayment), new { id = payment.Id }, payment);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPayment(Guid id)
    {
        var payment = await _paymentService.GetPaymentAsync(id, GetBusinessId());
        if (payment == null) return NotFound();
        return Ok(payment);
    }

    [HttpGet]
    public async Task<IActionResult> GetPayments([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var payments = await _paymentService.GetBusinessPaymentsAsync(GetBusinessId(), startDate, endDate);
        return Ok(payments);
    }

    [HttpGet("customer/{customerId}")]  
    public async Task<IActionResult> GetCustomerPayments(Guid customerId)
    {
        var payments = await _paymentService.GetCustomerPaymentsAsync(customerId, GetBusinessId());
        return Ok(payments);
    }
}