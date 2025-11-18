using FinLightSA.Models;
using FinLightSA.Models.DTOs;

namespace FinLightSA.Services;

public class AIFeedbackService : IAIFeedbackService
{
    private readonly ISupabaseService _supabase;

    public AIFeedbackService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<AITrainingData> SubmitFeedbackAsync(Guid businessId, Guid userId, SubmitAIFeedbackDto dto)
    {
        var transaction = await _supabase.GetAsync<BankTransaction>("bank_transactions", "id", dto.TransactionId);
        if (transaction == null) throw new KeyNotFoundException("Transaction not found");

        var feedback = new AITrainingData
        {
            Id = Guid.NewGuid(),
            BusinessId = businessId,
            BankTransactionId = dto.TransactionId,
            PredictedCategory = transaction.AiCategory,
            CorrectCategory = dto.CorrectCategory,
            ConfidenceScore = transaction.ConfidenceScore,
            FeedbackType = "manual",
            ProcessedBy = userId,
            FeedbackDate = DateTime.UtcNow
        };

        // Update the transaction's feedback category
        transaction.FeedbackCategory = dto.CorrectCategory;
        await _supabase.UpdateAsync("bank_transactions", "id", dto.TransactionId, transaction);

        return await _supabase.InsertAsync("ai_training_data", feedback);
    }

    public async Task<List<AITrainingData>> GetBusinessFeedbackAsync(Guid businessId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var feedback = await _supabase.GetAllAsync<AITrainingData>("ai_training_data", 
            new Dictionary<string, object> { ["business_id"] = businessId });

        if (startDate.HasValue)
            feedback = feedback.Where(f => f.FeedbackDate >= startDate.Value).ToList();

        if (endDate.HasValue)
            feedback = feedback.Where(f => f.FeedbackDate <= endDate.Value).ToList();

        return feedback.OrderByDescending(f => f.FeedbackDate).ToList();
    }

    public async Task<Dictionary<string, decimal>> GetCategorizationAccuracyAsync(Guid businessId)
    {
        var feedback = await GetBusinessFeedbackAsync(businessId);
        
        var accuracyByCategory = feedback
            .GroupBy(f => f.PredictedCategory ?? "Unknown")
            .ToDictionary(
                g => g.Key,
                g => {
                    var correct = g.Count(f => f.PredictedCategory == f.CorrectCategory);
                    return g.Count() > 0 ? (decimal)correct / g.Count() * 100 : 0;
                }
            );

        return accuracyByCategory;
    }
}