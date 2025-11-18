using System.ComponentModel.DataAnnotations;

namespace FinLightSA.Models.DTOs;

public class CreateJournalEntryDto
{
    [Required]
    public DateTime EntryDate { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }

    [StringLength(500)]
    public string? Memo { get; set; }

    public string? SourceType { get; set; } // Invoice, Payment, Manual, Import

    public Guid? SourceId { get; set; }

    [Required]
    [MinLength(2, ErrorMessage = "At least 2 journal lines required (1 debit, 1 credit)")]
    public List<JournalLineDto> Lines { get; set; } = new();
}

public class JournalLineDto
{
    [Required]
    public Guid AccountId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Debit { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Credit { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }
}

public class JournalEntryResponseDto
{
    public Guid Id { get; set; }
    public DateTime EntryDate { get; set; }
    public string? Reference { get; set; }
    public string? Memo { get; set; }
    public string? SourceType { get; set; }
    public Guid? SourceId { get; set; }
    public string? PostedByName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<JournalLineResponseDto> Lines { get; set; } = new();
}

public class JournalLineResponseDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}