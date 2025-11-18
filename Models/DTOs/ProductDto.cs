namespace FinLightSA.Models.DTOs;

public class CreateProductDto
{
    public string? Sku { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsService { get; set; } = true;
    public Guid? IncomeAccountId { get; set; }
}