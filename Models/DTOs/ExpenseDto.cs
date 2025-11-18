namespace FinLightSA.Models.DTOs;
using Microsoft.AspNetCore.Http;


public class CreateExpenseDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Notes { get; set; }
}

public class UploadReceiptDto
{
    public IFormFile Receipt { get; set; } = null!;
    public string? Notes { get; set; }
}

public class OCRResult
{
    public decimal? Amount { get; set; }
    public string? Vendor { get; set; }
    public DateTime? Date { get; set; }
    public decimal? VatAmount { get; set; }
    public string? Category { get; set; }
}