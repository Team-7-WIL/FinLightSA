using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public interface IAIFeedbackService
{
    Task<AITrainingData> SubmitFeedbackAsync(Guid businessId, Guid userId, SubmitAIFeedbackDto dto);
    Task<List<AITrainingData>> GetBusinessFeedbackAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null);
    Task<Dictionary<string, decimal>> GetCategorizationAccuracyAsync(Guid businessId);
}