using Postgrest.Models;
using Postgrest.Attributes;

namespace FinLightSA.Models;

public class BankStatement : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("file_name")]
    public string FileName { get; set; } = string.Empty;
    
    [Column("file_type")]
    public string FileType { get; set; } = string.Empty; // CSV, XLSX, PDF
    
    [Column("uploaded_by")]
    public Guid UploadedBy { get; set; }
    
    [Column("upload_date")]
    public DateTime UploadDate { get; set; }
    
    [Column("file_url")]
    public string FileUrl { get; set; } = string.Empty;
}

public class BankTransaction : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("bank_statement_id")]
    public Guid BankStatementId { get; set; }
    
    [Column("txn_date")]
    public DateTime TxnDate { get; set; }
    
    [Column("amount")]
    public decimal Amount { get; set; }
    
    [Column("direction")]
    public string Direction { get; set; } = string.Empty; // Debit, Credit
    
    [Column("description")]
    public string Description { get; set; } = string.Empty;
    
    [Column("reference")]
    public string? Reference { get; set; }
    
    [Column("matched_invoice_id")]
    public Guid? MatchedInvoiceId { get; set; }
    
    [Column("ai_category")]
    public string? AiCategory { get; set; }
    
    [Column("confidence_score")]
    public decimal? ConfidenceScore { get; set; }
    
    [Column("feedback_category")]
    public string? FeedbackCategory { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

public class Expense : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("user_id")]
    public Guid UserId { get; set; }
    
    [Column("category")]
    public string Category { get; set; } = string.Empty;
    
    [Column("amount")]
    public decimal Amount { get; set; }
    
    [Column("date")]
    public DateTime Date { get; set; }
    
    [Column("notes")]
    public string? Notes { get; set; }
    
    [Column("receipt_url")]
    public string? ReceiptUrl { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}