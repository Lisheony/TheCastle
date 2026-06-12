using Microsoft.AspNetCore.Http;

namespace FormulaireEtudiant.Services
{
    public interface IImageService
    {
        long MaxFileSize { get; }
        string[] AllowedContentTypes { get; }

        /// <summary>
        /// Returns null if valid, otherwise an error message.
        /// </summary>
        string? Validate(IFormFile file);

        /// <summary>
        /// Saves the file into wwwroot/images/{subFolder} and returns the public relative URL on success.
        /// </summary>
        Task<(bool Success, string? Url, string? ErrorMessage)> SaveAsync(IFormFile file, string subFolder = "profile");

        /// <summary>
        /// Deletes the file referenced by a public URL (e.g. /images/profile/xxx).
        /// </summary>
        Task<bool> DeleteAsync(string publicUrl);
    }
}
