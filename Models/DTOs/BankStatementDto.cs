namespace FinLightSA.Models.DTOs;
using Microsoft.AspNetCore.Http;

public class UploadBankStatementDto
{
    public IFormFile StatementFile { get; set; } = null!;
}

public class BankTransactionDto
{
    public Guid Id { get; set; }
    public DateTime TxnDate { get; set; }
    public decimal Amount { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? AiCategory { get; set; }
    public decimal? ConfidenceScore { get; set; }
}

public class CategorizationFeedbackDto
{
    public Guid TransactionId { get; set; }
    public string CorrectCategory { get; set; } = string.Empty;
}