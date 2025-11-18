using FinLightSA.Models.DTOs;
using Microsoft.AspNetCore.Http;

namespace FinLightSA.Services;

public interface IOCRService
{
    Task<OCRResult> ExtractReceiptDataAsync(IFormFile receiptImage);
}