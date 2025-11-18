using Postgrest.Models;
using Postgrest.Attributes;

namespace FinLightSA.Models;

public class Invoice : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("customer_id")]
    public Guid CustomerId { get; set; }
    
    [Column("number")]
    public string Number { get; set; } = string.Empty;
    
    [Column("status")]
    public string Status { get; set; } = "Draft";
    
    [Column("currency")]
    public string Currency { get; set; } = "ZAR";
    
    [Column("issue_date")]
    public DateTime IssueDate { get; set; }
    
    [Column("due_date")]
    public DateTime? DueDate { get; set; }
    
    [Column("subtotal")]
    public decimal Subtotal { get; set; }
    
    [Column("tax_total")]
    public decimal TaxTotal { get; set; }
    
    [Column("total")]
    public decimal Total { get; set; }
    
    [Column("notes")]
    public string? Notes { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties (not mapped to DB columns)
    public Customer? Customer { get; set; }
    public List<InvoiceItem> Items { get; set; } = new();
}

public class InvoiceItem : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("invoice_id")]
    public Guid InvoiceId { get; set; }
    
    [Column("product_id")]
    public Guid? ProductId { get; set; }
    
    [Column("description")]
    public string Description { get; set; } = string.Empty;
    
    [Column("quantity")]
    public decimal Quantity { get; set; }
    
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }
    
    [Column("tax_rate_id")]
    public Guid? TaxRateId { get; set; }
    
    [Column("line_subtotal")]
    public decimal LineSubtotal { get; set; }
    
    [Column("line_tax")]
    public decimal LineTax { get; set; }
    
    [Column("line_total")]
    public decimal LineTotal { get; set; }
}

public class Payment : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("customer_id")]
    public Guid? CustomerId { get; set; }
    
    [Column("reference")]
    public string? Reference { get; set; }
    
    [Column("payment_method")]
    public string PaymentMethod { get; set; } = string.Empty;
    
    [Column("payment_date")]
    public DateTime PaymentDate { get; set; }
    
    [Column("amount")]
    public decimal Amount { get; set; }
    
    [Column("notes")]
    public string? Notes { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}