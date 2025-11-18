namespace FinLightSA.Services;

public interface ISupabaseService
{
    Supabase.Client GetClient();
    Task<T?> GetAsync<T>(string table, string column, object value) where T : Postgrest.Models.BaseModel, new();
    Task<List<T>> GetAllAsync<T>(string table, Dictionary<string, object>? filters = null) where T : Postgrest.Models.BaseModel, new();
    Task<T> InsertAsync<T>(string table, T entity) where T : Postgrest.Models.BaseModel, new();
    Task<T> UpdateAsync<T>(string table, string idColumn, object id, T entity) where T : Postgrest.Models.BaseModel, new();
    Task<bool> DeleteAsync(string table, string idColumn, object id);
    Task<string> ExecuteRpcAsync(string functionName, Dictionary<string, object> parameters);
}