using System.ComponentModel.DataAnnotations;

namespace FinLightSA.Models.DTOs;

public class SubmitAIFeedbackDto
{
    [Required]
    public Guid TransactionId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string CorrectCategory { get; set; } = string.Empty;
}

public class AIAccuracyReportDto
{
    public Dictionary<string, decimal> AccuracyByCategory { get; set; } = new();
    public decimal OverallAccuracy { get; set; }
    public int TotalFeedbackCount { get; set; }
}