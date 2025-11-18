namespace FinLightSA.Services;

public interface IAICategoryService
{
    Task<string> PredictCategoryAsync(string description, decimal amount);
    Task SubmitFeedbackAsync(Guid transactionId, string predictedCategory, string correctCategory, decimal confidenceScore);
}