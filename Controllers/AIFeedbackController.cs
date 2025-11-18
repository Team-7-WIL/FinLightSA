using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinLightSA.Models.DTOs;
using FinLightSA.Services;
using System.Security.Claims;

namespace FinLightSA.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AIFeedbackController : ControllerBase
{
    private readonly IAIFeedbackService _aiFeedbackService;
    private readonly IAuditService _auditService;

    public AIFeedbackController(IAIFeedbackService aiFeedbackService, IAuditService auditService)
    {
        _aiFeedbackService = aiFeedbackService;
        _auditService = auditService;
    }

    private Guid GetBusinessId() => Guid.Parse(User.FindFirstValue("business_id") ?? throw new UnauthorizedAccessException());
    private Guid GetUserId() => Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost]
    public async Task<IActionResult> SubmitFeedback([FromBody] SubmitAIFeedbackDto dto)
    {
        var feedback = await _aiFeedbackService.SubmitFeedbackAsync(GetBusinessId(), GetUserId(), dto);
        await _auditService.LogActionAsync(GetUserId(), GetBusinessId(), "CREATE", "AIFeedback", feedback.Id);
        return Ok(feedback);
    }

    [HttpGet]
    public async Task<IActionResult> GetFeedback([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var feedback = await _aiFeedbackService.GetBusinessFeedbackAsync(GetBusinessId(), startDate, endDate);
        return Ok(feedback);
    }

    [HttpGet("accuracy")]
    public async Task<IActionResult> GetAccuracyReport()
    {
        var accuracyByCategory = await _aiFeedbackService.GetCategorizationAccuracyAsync(GetBusinessId());
        
        var report = new AIAccuracyReportDto
        {
            AccuracyByCategory = accuracyByCategory,
            OverallAccuracy = accuracyByCategory.Values.Any() ? accuracyByCategory.Values.Average() : 0,
            TotalFeedbackCount = accuracyByCategory.Values.Count
        };

        return Ok(report);
    }
}