using Microsoft.AspNetCore.Http;

namespace MytttonSchool.Services
{
    public interface IImageService
    {
        long MaxFileSize { get; }
        string[] AllowedContentTypes { get; }
        string? Validate(IFormFile file);
        Task<(bool Success, string? Url, string? ErrorMessage)> SaveAsync(IFormFile file, string subFolder = "profile");
        Task<bool> DeleteAsync(string publicUrl);
    }
}
