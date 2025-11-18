using System.ComponentModel.DataAnnotations;

namespace FinLightSA.Models.DTOs;

public class CreateTaxRateDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0, 100, ErrorMessage = "Rate must be between 0 and 100")]
    public decimal Rate { get; set; }
}

public class TaxRateResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public DateTime CreatedAt { get; set; }
}