using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FinLightSA.Models;

namespace FinLightSA.Services
{
    public class AICategoryService : IAICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly ISupabaseService _supabase;

        public AICategoryService(HttpClient httpClient, ISupabaseService supabase)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _supabase = supabase ?? throw new ArgumentNullException(nameof(supabase));
        }

        public async Task<string> PredictCategoryAsync(string description, decimal amount)
        {
            try
            {
                var payload = new { description, amount };
                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("predict", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<CategoryPredictionResponse>();
                return result?.Category ?? "Uncategorized";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AICategoryService] Prediction failed: {ex.Message}");
                return CategorizeByKeywords(description);
            }
        }

        public async Task SubmitFeedbackAsync(Guid transactionId, string predictedCategory, string correctCategory, decimal confidenceScore)
        {
            try
            {
                // ✅ Use the proper AITrainingData model instead of anonymous type
                var feedback = new AITrainingData
                {
                    Id = Guid.NewGuid(),
                    BankTransactionId = transactionId,
                    PredictedCategory = predictedCategory,
                    CorrectCategory = correctCategory,
                    ConfidenceScore = confidenceScore,
                    FeedbackType = "manual",
                    FeedbackDate = DateTime.UtcNow,
                    BusinessId = Guid.Empty, // Will be set by the calling service
                    ProcessedBy = null
                };

                await _supabase.InsertAsync("ai_training_data", feedback);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AICategoryService] Feedback submission failed: {ex.Message}");
            }
        }

        private string CategorizeByKeywords(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return "Uncategorized";

            var lower = description.ToLower();
            if (lower.Contains("fuel") || lower.Contains("petrol") || lower.Contains("diesel")) return "Fuel";
            if (lower.Contains("office") || lower.Contains("stationery")) return "Office Supplies";
            if (lower.Contains("internet") || lower.Contains("phone") || lower.Contains("data")) return "Utilities";
            if (lower.Contains("advertising") || lower.Contains("marketing")) return "Marketing";
            return "Uncategorized";
        }

        private class CategoryPredictionResponse
        {
            public string Category { get; set; } = string.Empty;
            public decimal Confidence { get; set; }
        }
    }
}
