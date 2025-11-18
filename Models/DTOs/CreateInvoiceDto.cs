using System.ComponentModel.DataAnnotations;

namespace FinLightSA.Models.DTOs;

public class CreateInvoiceDto
{
    [Required]
    public Guid CustomerId { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required")]
    public List<InvoiceItemDto> Items { get; set; } = new();
    
    [StringLength(1000)]
    public string? Notes { get; set; }
}

public class InvoiceItemDto
{
    public Guid? ProductId { get; set; }

    [Required]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.0001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public decimal Quantity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
    public decimal UnitPrice { get; set; }
    
    public Guid? TaxRateId { get; set; }
}

public class InvoiceResponseDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal Total { get; set; }
    public DateTime? DueDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
}


