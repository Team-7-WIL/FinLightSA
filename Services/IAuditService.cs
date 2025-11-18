using FinLightSA.Models;

namespace FinLightSA.Services;

public interface IAuditService
{
    Task LogActionAsync(Guid? userId, Guid? businessId, string actionType, string module, Guid? recordId = null, string? details = null);
    Task<List<AuditLog>> GetBusinessAuditLogsAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
    Task<List<AuditLog>> GetUserAuditLogsAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null);
}