using Postgrest.Models;
using Postgrest.Attributes;

namespace FinLightSA.Models;

// Tax Rates Table
public class TaxRate : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    
    [Column("rate")]
    public decimal Rate { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

// Payment Allocations Table
public class PaymentAllocation : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("payment_id")]
    public Guid PaymentId { get; set; }
    
    [Column("invoice_id")]
    public Guid InvoiceId { get; set; }
    
    [Column("amount")]
    public decimal Amount { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Payment? Payment { get; set; }
    public Invoice? Invoice { get; set; }
}

// Chart of Accounts Table
public class ChartOfAccount : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("code")]
    public string Code { get; set; } = string.Empty;
    
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    
    [Column("type")]
    public string Type { get; set; } = string.Empty;
    
    [Column("is_active")]
    public bool IsActive { get; set; } = true;
    
    [Column("parent_id")]
    public Guid? ParentId { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public ChartOfAccount? Parent { get; set; }
    public List<ChartOfAccount> Children { get; set; } = new();
}

// Journal Entries Table
public class JournalEntry : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("entry_date")]
    public DateTime EntryDate { get; set; }
    
    [Column("reference")]
    public string? Reference { get; set; }
    
    [Column("memo")]
    public string? Memo { get; set; }
    
    [Column("source_type")]
    public string? SourceType { get; set; }
    
    [Column("source_id")]
    public Guid? SourceId { get; set; }
    
    [Column("posted_by")]
    public Guid? PostedBy { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public List<JournalLine> Lines { get; set; } = new();
    public User? PostedByUser { get; set; }
}

// Journal Lines Table
public class JournalLine : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("journal_entry_id")]
    public Guid JournalEntryId { get; set; }
    
    [Column("account_id")]
    public Guid AccountId { get; set; }
    
    [Column("debit")]
    public decimal Debit { get; set; }
    
    [Column("credit")]
    public decimal Credit { get; set; }
    
    [Column("description")]
    public string? Description { get; set; }
    
    // Navigation properties
    public JournalEntry? JournalEntry { get; set; }
    public ChartOfAccount? Account { get; set; }
}

// AI Training Data Table
public class AITrainingData : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("bank_transaction_id")]
    public Guid BankTransactionId { get; set; }
    
    [Column("predicted_category")]
    public string? PredictedCategory { get; set; }
    
    [Column("correct_category")]
    public string CorrectCategory { get; set; } = string.Empty;
    
    [Column("model_version")]
    public string? ModelVersion { get; set; }
    
    [Column("confidence_score")]
    public decimal? ConfidenceScore { get; set; }
    
    [Column("feedback_type")]
    public string FeedbackType { get; set; } = "manual";
    
    [Column("processed_by")]
    public Guid? ProcessedBy { get; set; }
    
    [Column("feedback_date")]
    public DateTime FeedbackDate { get; set; }
    
    // Navigation properties
    public BankTransaction? BankTransaction { get; set; }
    public User? ProcessedByUser { get; set; }
}

// Audit Logs Table
public class AuditLog : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("user_id")]
    public Guid? UserId { get; set; }
    
    [Column("action_type")]
    public string ActionType { get; set; } = string.Empty;
    
    [Column("module")]
    public string Module { get; set; } = string.Empty;
    
    [Column("record_id")]
    public Guid? RecordId { get; set; }
    
    [Column("old_value")]
    public string? OldValue { get; set; }
    
    [Column("new_value")]
    public string? NewValue { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public User? User { get; set; }
    public Business? Business { get; set; }
}