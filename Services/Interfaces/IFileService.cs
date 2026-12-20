namespace FazlaISPARTA.Services.Interfaces
{
    public interface IFileService
    {
        /// <summary>Görseli wwwroot/uploads/{folder} altına kaydeder ve "/uploads/..." yolunu döner. Geçersizse hata mesajı döner.</summary>
        Task<(string? Path, string? Error)> SaveImageAsync(IFormFile file, string folder);
        void Delete(string? relativePath);
    }
}
