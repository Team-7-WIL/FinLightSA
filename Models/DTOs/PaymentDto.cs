using System.ComponentModel.DataAnnotations;

namespace FinLightSA.Models.DTOs;

public class CreatePaymentDto
{
    public Guid? CustomerId { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
    
    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;
    
    [Required]
    public DateTime PaymentDate { get; set; }
    
    [StringLength(100)]
    public string? Reference { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    [Required]
    [MinLength(1, ErrorMessage = "At least one allocation is required")]
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
}

public class PaymentAllocationDto
{
    [Required]
    public Guid InvoiceId { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
}

public class PaymentResponseDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public string? Reference { get; set; }
    public string? CustomerName { get; set; }
}