using Postgrest.Models;
using Postgrest.Attributes;

namespace FinLightSA.Models;

public class Business : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    
    [Column("industry")]
    public string? Industry { get; set; }
    
    [Column("subscription_plan")]
    public string SubscriptionPlan { get; set; } = "Free";
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

public class Customer : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    
    [Column("email")]
    public string? Email { get; set; }
    
    [Column("phone")]
    public string? Phone { get; set; }
    
    [Column("address")]
    public string? Address { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

public class Product : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("sku")]
    public string? Sku { get; set; }
    
    [Column("name")]
    public string Name { get; set; } = string.Empty;
    
    [Column("description")]
    public string? Description { get; set; }
    
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }
    
    [Column("is_service")]
    public bool IsService { get; set; }
    
    [Column("income_account_id")]
    public Guid? IncomeAccountId { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}