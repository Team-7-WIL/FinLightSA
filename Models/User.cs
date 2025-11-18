using Postgrest.Models;
using Postgrest.Attributes;

namespace FinLightSA.Models;

public class User : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;
    
    [Column("email")]
    public string Email { get; set; } = string.Empty;
    
    [Column("phone")]
    public string? Phone { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [Column("last_login")]
    public DateTime? LastLogin { get; set; }
}

public class UserBusinessRole : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }
    
    [Column("user_id")]
    public Guid UserId { get; set; }
    
    [Column("business_id")]
    public Guid BusinessId { get; set; }
    
    [Column("role")]
    public string Role { get; set; } = "Staff";
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}