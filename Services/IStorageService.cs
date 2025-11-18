using Microsoft.AspNetCore.Http;

namespace FinLightSA.Services;

public interface IStorageService
{
    Task<string> UploadFileAsync(IFormFile file, string path);
    Task<bool> DeleteFileAsync(string path);
    Task<string> GetSignedUrlAsync(string path, int expiryMinutes = 60);
}