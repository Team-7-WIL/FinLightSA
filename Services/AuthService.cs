using FinLightSA.Models.DTOs;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FinLightSA.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _supabaseUrl;
    private readonly string _supabaseKey;

    public AuthService(IConfiguration configuration, HttpClient httpClient)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _supabaseUrl = configuration["Supabase:Url"] ?? throw new InvalidOperationException("Supabase URL not configured");
        _supabaseKey = configuration["Supabase:AnonKey"] ?? throw new InvalidOperationException("Supabase key not configured");
        
        // ✅ Set headers once in constructor
        if (!_httpClient.DefaultRequestHeaders.Contains("apikey"))
        {
            _httpClient.DefaultRequestHeaders.Add("apikey", _supabaseKey);
        }
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // ✅ Trim whitespace from inputs
        dto.Email = dto.Email?.Trim() ?? string.Empty;
        dto.FullName = dto.FullName?.Trim() ?? string.Empty;
        dto.Phone = dto.Phone?.Trim();

        // ✅ Validate email format
        if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(dto.Email))
        {
            throw new ArgumentException("Invalid email format");
        }

        var payload = new
        {
            email = dto.Email,
            password = dto.Password,
            data = new
            {
                full_name = dto.FullName,
                phone = dto.Phone ?? string.Empty
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_supabaseUrl}/auth/v1/signup", content);
        
        var responseBody = await response.Content.ReadAsStringAsync();
        
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Registration failed: {response.StatusCode} - {responseBody}");
        }

        var result = JsonSerializer.Deserialize<SupabaseAuthResponse>(responseBody, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (result?.User == null)
            throw new InvalidOperationException("Registration failed - no user returned");

        return new AuthResponseDto
        {
            AccessToken = result.AccessToken ?? string.Empty,
            RefreshToken = result.RefreshToken ?? string.Empty,
            User = new UserDto
            {
                Id = Guid.Parse(result.User.Id),
                FullName = result.User.UserMetadata?.FullName ?? dto.FullName,
                Email = result.User.Email,
                Phone = dto.Phone
            }
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // ✅ Trim email
        dto.Email = dto.Email?.Trim() ?? string.Empty;

        var payload = new 
        { 
            email = dto.Email, 
            password = dto.Password 
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        
        // ✅ Correct endpoint for password grant
        var response = await _httpClient.PostAsync($"{_supabaseUrl}/auth/v1/token?grant_type=password", content);
        
        var responseBody = await response.Content.ReadAsStringAsync();
        
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Login failed: {response.StatusCode} - {responseBody}");
        }

        var result = JsonSerializer.Deserialize<SupabaseAuthResponse>(responseBody, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (result?.User == null)
            throw new InvalidOperationException("Login failed - no user returned");

        return new AuthResponseDto
        {
            AccessToken = result.AccessToken ?? string.Empty,
            RefreshToken = result.RefreshToken ?? string.Empty,
            User = new UserDto
            {
                Id = Guid.Parse(result.User.Id),
                FullName = result.User.UserMetadata?.FullName ?? string.Empty,
                Email = result.User.Email,
                Phone = result.User.Phone ?? string.Empty
            }
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var payload = new { refresh_token = refreshToken };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync($"{_supabaseUrl}/auth/v1/token?grant_type=refresh_token", content);
        
        var responseBody = await response.Content.ReadAsStringAsync();
        
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Token refresh failed: {response.StatusCode} - {responseBody}");
        }

        var result = JsonSerializer.Deserialize<SupabaseAuthResponse>(responseBody, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (result?.User == null)
            throw new InvalidOperationException("Token refresh failed - no user returned");

        return new AuthResponseDto
        {
            AccessToken = result.AccessToken ?? string.Empty,
            RefreshToken = result.RefreshToken ?? string.Empty,
            User = new UserDto
            {
                Id = Guid.Parse(result.User.Id),
                FullName = result.User.UserMetadata?.FullName ?? string.Empty,
                Email = result.User.Email
            }
        };
    }

    // ✅ Updated response models with correct JSON property names
    private class SupabaseAuthResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
        
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }
        
        [JsonPropertyName("user")]
        public SupabaseUser? User { get; set; }
    }

    private class SupabaseUser
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
        
        [JsonPropertyName("phone")]
        public string? Phone { get; set; }
        
        [JsonPropertyName("user_metadata")]
        public UserMetadata? UserMetadata { get; set; }
    }

    private class UserMetadata
    {
        [JsonPropertyName("full_name")]
        public string? FullName { get; set; }
        
        [JsonPropertyName("phone")]
        public string? Phone { get; set; }
    }
}