using FinLightSA.Models;

namespace FinLightSA.Services;

public class AuditService : IAuditService
{
    private readonly ISupabaseService _supabase;

    public AuditService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task LogActionAsync(Guid? userId, Guid? businessId, string actionType, string module, Guid? recordId = null, string? details = null)
    {
        try
        {
            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                BusinessId = businessId ?? Guid.Empty,
                UserId = userId,
                ActionType = actionType,
                Module = module,
                RecordId = recordId,
                OldValue = null,
                NewValue = details, // Store details in NewValue field
                CreatedAt = DateTime.UtcNow
            };

            await _supabase.InsertAsync("audit_logs", log);
        }
        catch (Exception ex)
        {
            // Log the error but don't throw - audit logging should not break application flow
            Console.WriteLine($"[AuditService] Failed to log action: {ex.Message}");
        }
    }

    public async Task<List<AuditLog>> GetBusinessAuditLogsAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var logs = await _supabase.GetAllAsync<AuditLog>("audit_logs", 
            new Dictionary<string, object> { ["business_id"] = businessId });
        
        if (startDate.HasValue)
            logs = logs.Where(l => l.CreatedAt >= startDate.Value).ToList();
        
        if (endDate.HasValue)
            logs = logs.Where(l => l.CreatedAt <= endDate.Value).ToList();
        
        return logs.OrderByDescending(l => l.CreatedAt).ToList();
    }

    public async Task<List<AuditLog>> GetUserAuditLogsAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var logs = await _supabase.GetAllAsync<AuditLog>("audit_logs", 
            new Dictionary<string, object> { ["user_id"] = userId });
        
        if (startDate.HasValue)
            logs = logs.Where(l => l.CreatedAt >= startDate.Value).ToList();
        
        if (endDate.HasValue)
            logs = logs.Where(l => l.CreatedAt <= endDate.Value).ToList();
        
        return logs.OrderByDescending(l => l.CreatedAt).ToList();
    }
}