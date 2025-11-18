using Supabase;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FinLightSA.Services;

public class SupabaseService : ISupabaseService
{
    private readonly Supabase.Client _client;
    private readonly IConfiguration _configuration;

    public SupabaseService(IConfiguration configuration)
    {
        _configuration = configuration;
        var supabaseUrl = configuration["Supabase:Url"] ?? throw new InvalidOperationException("Supabase URL not configured");
        var supabaseKey = configuration["Supabase:ServiceRoleKey"] ?? throw new InvalidOperationException("Supabase key not configured");
        
        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = false,
            // Use service role key for backend operations
            Headers = new Dictionary<string, string>
            {
                { "apikey", supabaseKey }
            }
        };

        _client = new Supabase.Client(supabaseUrl, supabaseKey, options);
        _client.InitializeAsync().Wait();
    }

    public Supabase.Client GetClient() => _client;

    public async Task<T?> GetAsync<T>(string table, string column, object value) where T : Postgrest.Models.BaseModel, new()
    {
        var response = await _client.From<T>()
            .Where(x => x.GetType().GetProperty(column)!.GetValue(x)!.Equals(value))
            .Single();
        return response;
    }

    public async Task<List<T>> GetAllAsync<T>(string table, Dictionary<string, object>? filters = null) where T : Postgrest.Models.BaseModel, new()
    {
        var query = _client.From<T>();

        if (filters != null)
        {
            foreach (var filter in filters)
            {
                // Cast to Postgrest.Table<T> to use Filter, then cast back to ISupabaseTable<T, RealtimeChannel>
                query = (Supabase.Interfaces.ISupabaseTable<T, Supabase.Realtime.RealtimeChannel>)
                    ((Postgrest.Table<T>)query).Filter(filter.Key, Postgrest.Constants.Operator.Equals, filter.Value);
            }
        }

        var response = await ((Postgrest.Table<T>)query).Get();
        return response.Models;
    }

    public async Task<T> InsertAsync<T>(string table, T entity) where T : Postgrest.Models.BaseModel, new()
    {
        var response = await _client.From<T>().Insert(entity);
        return response.Models.First();
    }

    public async Task<T> UpdateAsync<T>(string table, string idColumn, object id, T entity) where T : Postgrest.Models.BaseModel, new()
    {
        var response = await _client.From<T>().Update(entity);
        return response.Models.First();
    }
        
    public async Task<bool> DeleteAsync(string table, string idColumn, object id)
    {
        // Use reflection to get the generic type for the table
        // This requires more context about how you map table names to models.
        throw new NotImplementedException("DeleteAsync(string, string, object) is not implemented. You need to provide a mapping from table name to model type.");
    }

    public async Task<string> ExecuteRpcAsync(string functionName, Dictionary<string, object> parameters)
    {
        var response = await _client.Rpc(functionName, parameters);
        return response.Content ?? string.Empty;
    }

   
}