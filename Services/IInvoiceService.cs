using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IInvoiceService
{
    Task<Invoice> CreateInvoiceAsync(Guid businessId, Guid userId, CreateInvoiceDto dto);
    Task<Invoice?> GetInvoiceAsync(Guid invoiceId, Guid businessId);
    Task<List<Invoice>> GetBusinessInvoicesAsync(Guid businessId);
    Task<Invoice> UpdateInvoiceStatusAsync(Guid invoiceId, Guid businessId, string status);
    Task<byte[]> GenerateInvoicePdfAsync(Guid invoiceId, Guid businessId);
}