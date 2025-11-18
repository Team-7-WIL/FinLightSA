using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class JournalEntryController : ControllerBase
{
    private readonly IJournalEntryService _journalEntryService;
    private readonly IAuditService _auditService;

    public JournalEntryController(IJournalEntryService journalEntryService, IAuditService auditService)
    {
        _journalEntryService = journalEntryService;
        _auditService = auditService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> CreateJournalEntry([FromBody] CreateJournalEntryDto dto)
    {
        var entry = await _journalEntryService.CreateJournalEntryAsync(GetBusinessId(), GetUserId(), dto);
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "POST_JOURNAL", "JournalEntry", entry.Id);
        return CreatedAtAction(nameof(GetJournalEntry), new { id = entry.Id }, entry);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetJournalEntry(Guid id)
    {
        var entry = await _journalEntryService.GetJournalEntryAsync(id, GetBusinessId());
        if (entry == null) return NotFound();
        return Ok(entry);
    }

    [HttpGet]
    public async Task<IActionResult> GetJournalEntries([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var entries = await _journalEntryService.GetBusinessJournalEntriesAsync(GetBusinessId(), startDate, endDate);
        return Ok(entries);
    }

    [HttpGet("ledger/{accountId}")]
    public async Task<IActionResult> GetAccountLedger(Guid accountId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var ledger = await _journalEntryService.GetAccountLedgerAsync(accountId, GetBusinessId(), startDate, endDate);
        return Ok(ledger);
    }

    [HttpPost("from-invoice/{invoiceId}")]
    public async Task<IActionResult> CreateJournalFromInvoice(Guid invoiceId)
    {
        var entry = await _journalEntryService.CreateJournalFromInvoiceAsync(invoiceId, GetBusinessId(), GetUserId());
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "POST_JOURNAL", "JournalEntry", entry.Id, $"From Invoice: {invoiceId}");
        return Ok(entry);
    }

    [HttpPost("from-payment/{paymentId}")]
    public async Task<IActionResult> CreateJournalFromPayment(Guid paymentId)
    {
        var entry = await _journalEntryService.CreateJournalFromPaymentAsync(paymentId, GetBusinessId(), GetUserId());
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "POST_JOURNAL", "JournalEntry", entry.Id, $"From Payment: {paymentId}");
        return Ok(entry);
    }
}