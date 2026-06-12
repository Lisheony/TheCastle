using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace FormulaireEtudiant.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public long MaxFileSize => 2 * 1024 * 1024; // 2 MB

        public string[] AllowedContentTypes => new[] { "image/jpeg", "image/png", "image/webp" };

        public string? Validate(IFormFile file)
        {
            if (file == null)
                return "Aucun fichier reçu";
            if (file.Length == 0)
                return "Fichier vide";
            if (file.Length > MaxFileSize)
                return $"Le fichier dépasse la taille maximale autorisée de {MaxFileSize / (1024 * 1024)} MB.";
            if (!AllowedContentTypes.Contains(file.ContentType))
                return "Type de fichier non autorisé. Autorisés: JPEG, PNG, WebP.";

            return null;
        }

        public async Task<(bool Success, string? Url, string? ErrorMessage)> SaveAsync(IFormFile file, string subFolder = "profile")
        {
            try
            {
                var folder = Path.Combine(_env.WebRootPath, "images", subFolder);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var ext = Path.GetExtension(file.FileName);
                var fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" + Guid.NewGuid().ToString("N") + ext;
                var fullPath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var url = $"/images/{subFolder}/{fileName}";
                return (true, url, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        public Task<bool> DeleteAsync(string publicUrl)
        {
            if (string.IsNullOrEmpty(publicUrl))
                return Task.FromResult(false);

            var relative = publicUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
