using RestSharp;
using FinLightSA.Models;
using Microsoft.Extensions.Configuration;

namespace FinLightSA.Services;

public interface IStitchService
{
    Task<string> GetAuthorizationUrlAsync(Guid businessId);
    Task<List<BankTransaction>> FetchTransactionsAsync(string accountId, DateTime? startDate = null, DateTime? endDate = null);
    Task<List<BankAccount>> GetLinkedAccountsAsync(Guid businessId);
}

public class StitchService : IStitchService
{
    private readonly IConfiguration _configuration;
    private readonly RestClient _client;
    private readonly ISupabaseService _supabase;

    public StitchService(IConfiguration configuration, ISupabaseService supabase)
    {
        _configuration = configuration;
        _supabase = supabase;
        _client = new RestClient("https://api.stitch.money");
    }

    public async Task<string> GetAuthorizationUrlAsync(Guid businessId)
    {
        var clientId = _configuration["Stitch:ClientId"];
        var redirectUri = _configuration["Stitch:RedirectUri"];
        
        var authUrl = $"https://secure.stitch.money/connect?client_id={clientId}" +
                      $"&redirect_uri={redirectUri}&scope=accounts transactions" +
                      $"&state={businessId}";
        
        return await Task.FromResult(authUrl);
    }

    public async Task<List<BankTransaction>> FetchTransactionsAsync(string accountId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var request = new RestRequest($"/graphql", Method.Post);
        request.AddHeader("Authorization", $"Bearer {await GetAccessTokenAsync()}");
        
        var query = @"
        {
            node(id: """ + accountId + @""") {
                ... on BankAccount {
                    transactions(
                        first: 100
                        from: """ + (startDate?.ToString("yyyy-MM-dd") ?? "2024-01-01") + @"""
                        to: """ + (endDate?.ToString("yyyy-MM-dd") ?? DateTime.UtcNow.ToString("yyyy-MM-dd")) + @"""
                    ) {
                        edges {
                            node {
                                id
                                amount { quantity currency }
                                description
                                date
                                reference
                            }
                        }
                    }
                }
            }
        }";

        request.AddJsonBody(new { query });
        var response = await _client.ExecuteAsync(request);
        
        // Parse response and convert to BankTransaction models
        var transactions = ParseStitchResponse(response.Content);
        return transactions;
    }

    public async Task<List<BankAccount>> GetLinkedAccountsAsync(Guid businessId)
    {
        // Implementation to fetch linked bank accounts from Stitch
        throw new NotImplementedException();
    }

    private async Task<string> GetAccessTokenAsync()
    {
        // Implement OAuth token refresh logic
        throw new NotImplementedException();
    }

    private List<BankTransaction> ParseStitchResponse(string json)
    {
        // Parse Stitch GraphQL response
        throw new NotImplementedException();
    }
}

public class BankAccount
{
    public string Id { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
}