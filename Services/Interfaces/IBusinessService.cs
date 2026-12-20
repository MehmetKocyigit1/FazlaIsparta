using FazlaISPARTA.ViewModels.Businesses;
using FazlaISPARTA.ViewModels.Shared;

namespace FazlaISPARTA.Services.Interfaces
{
    public interface IBusinessService
    {
        /// <summary>Giriş yapan işletme kullanıcısının işletme Id'si (yoksa null).</summary>
        Task<int?> GetIdByOwnerAsync(string ownerUserId);
        Task<bool> IsApprovedByOwnerAsync(string ownerUserId);

        // Public
        Task<List<BusinessCardViewModel>> GetApprovedAsync(string? district);
        Task<BusinessDetailsViewModel?> GetDetailsAsync(int id, string? userId, bool canFavorite);

        // İşletme paneli
        Task<BusinessProfileViewModel?> GetProfileAsync(int businessId);
        Task<ServiceResult> UpdateProfileAsync(int businessId, BusinessProfileViewModel model);

        // Admin
        Task<DataTablesResponse<AdminBusinessRow>> GetAdminTableAsync(DataTablesRequest request, string? status);
        Task<ServiceResult> SetApprovalAsync(int businessId, bool approved);
    }
}
