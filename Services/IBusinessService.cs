using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IBusinessService
{
    Task<FinancialSummaryDto> GetFinancialSummaryAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
}