using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class InvoiceService : IInvoiceService
{
    private readonly ISupabaseService _supabase;

    public InvoiceService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<Invoice> CreateInvoiceAsync(Guid businessId, Guid userId, CreateInvoiceDto dto)
    {
        var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            CustomerId = dto.CustomerId,
            Number = invoiceNumber,
            Status = "Draft",
            Currency = "ZAR",
            IssueDate = DateTime.UtcNow,
            DueDate = dto.DueDate ?? DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow
        };

        decimal subtotal = 0;
        decimal taxTotal = 0;
        
        foreach (var itemDto in dto.Items)
        {
            var lineSubtotal = itemDto.Quantity * itemDto.UnitPrice;
            decimal lineTax = 0;

            // Calculate tax if tax rate is provided
            if (itemDto.TaxRateId.HasValue)
            {
                var taxRate = await _supabase.GetAsync<TaxRate>("tax_rates", "id", itemDto.TaxRateId.Value);
                if (taxRate != null)
                {
                    lineTax = lineSubtotal * (taxRate.Rate / 100);
                }
            }

            var lineTotal = lineSubtotal + lineTax;
            subtotal += lineSubtotal;
            taxTotal += lineTax;
            
            invoice.Items.Add(new InvoiceItem
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice.Id,
                ProductId = itemDto.ProductId,
                Description = itemDto.Description,
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice,
                TaxRateId = itemDto.TaxRateId,
                LineSubtotal = lineSubtotal,
                LineTax = lineTax,
                LineTotal = lineTotal
            });
        }

        invoice.Subtotal = subtotal;
        invoice.TaxTotal = taxTotal;
        invoice.Total = subtotal + taxTotal;

        await _supabase.InsertAsync("invoices", invoice);
        
        foreach (var item in invoice.Items)
        {
            await _supabase.InsertAsync("invoice_items", item);
        }

        return invoice;
    }

    public async Task<Invoice?> GetInvoiceAsync(Guid invoiceId, Guid businessId)
    {
        var invoice = await _supabase.GetAsync<Invoice>("invoices", "id", invoiceId);
        if (invoice == null || invoice.BusinessId != businessId) return null;
        
        invoice.Items = await _supabase.GetAllAsync<InvoiceItem>("invoice_items", 
            new Dictionary<string, object> { ["invoice_id"] = invoiceId });
        invoice.Customer = await _supabase.GetAsync<Customer>("customers", "id", invoice.CustomerId);
        
        return invoice;
    }

    public async Task<List<Invoice>> GetBusinessInvoicesAsync(Guid businessId)
    {
        return await _supabase.GetAllAsync<Invoice>("invoices", 
            new Dictionary<string, object> { ["business_id"] = businessId });
    }

    public async Task<Invoice> UpdateInvoiceStatusAsync(Guid invoiceId, Guid businessId, string status)
    {
        var invoice = await GetInvoiceAsync(invoiceId, businessId);
        if (invoice == null) throw new KeyNotFoundException("Invoice not found");
        
        invoice.Status = status;
        
        return await _supabase.UpdateAsync("invoices", "id", invoiceId, invoice);
    }

    public async Task<byte[]> GenerateInvoicePdfAsync(Guid invoiceId, Guid businessId)
    {
        var invoice = await GetInvoiceAsync(invoiceId, businessId);
        if (invoice == null) throw new KeyNotFoundException("Invoice not found");
        
        // TODO: Implement PDF generation using a library like QuestPDF or iTextSharp
        throw new NotImplementedException("PDF generation not yet implemented");
    }
}