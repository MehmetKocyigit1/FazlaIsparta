using FazlaISPARTA.Services.Interfaces;

namespace FazlaISPARTA.Services
{
    public class FileService : IFileService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxBytes = 2 * 1024 * 1024; // 2 MB

        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<(string? Path, string? Error)> SaveImageAsync(IFormFile file, string folder)
        {
            if (file.Length == 0) return (null, "Dosya boş.");
            if (file.Length > MaxBytes) return (null, "Görsel en fazla 2 MB olabilir.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return (null, "Sadece JPG, PNG veya WEBP yükleyebilirsiniz.");

            // Kullanıcının verdiği dosya adı kullanılmaz; çakışma ve güvenlik için rastgele ad üretilir.
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var dir = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(dir);

            await using (var stream = File.Create(Path.Combine(dir, fileName)))
            {
                await file.CopyToAsync(stream);
            }
            return ($"/uploads/{folder}/{fileName}", null);
        }

        public void Delete(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/")) return;
            var full = Path.GetFullPath(Path.Combine(_env.WebRootPath, relativePath.TrimStart('/')));
            var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
            if (full.StartsWith(uploadsRoot) && File.Exists(full))
                File.Delete(full);
        }
    }
}
