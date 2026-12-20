using FazlaISPARTA.ViewModels.Shared;
using FazlaISPARTA.ViewModels.Students;

namespace FazlaISPARTA.Services.Interfaces
{
    /// <summary>Öğrenci doğrulaması (okul e-postası kontrolü).</summary>
    public interface IStudentService
    {
        Task<bool> IsVerifiedAsync(string userId);
        Task<StudentVerificationViewModel> GetStatusAsync(string userId);
        Task<ServiceResult> VerifyAsync(string userId, string studentEmail);
    }
}
