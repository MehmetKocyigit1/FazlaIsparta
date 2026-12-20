using FazlaISPARTA.ViewModels.Packages;
using FazlaISPARTA.ViewModels.Shared;

namespace FazlaISPARTA.Services.Interfaces
{
    public interface IPackageService
    {
        // ---- Public site ----
        Task<PagedResult<PackageCardViewModel>> SearchAsync(PackageFilterViewModel filter);
        Task<PackageDetailsViewModel?> GetDetailsAsync(int id, string? userId);
        Task<List<PackageCardViewModel>> GetTodaysDealsAsync(int count);
        Task<List<PackageCardViewModel>> GetFavoriteDealsAsync(string userId, int count);
        Task<List<PackageCardViewModel>> GetActiveByBusinessAsync(int businessId);

        // ---- İşletme paneli (her metot businessId ile sahiplik kontrolü yapar) ----
        Task<DataTablesResponse<BusinessPackageRow>> GetBusinessTableAsync(int businessId, DataTablesRequest request);
        Task<PackageFormViewModel?> GetFormAsync(int businessId, int packageId);
        Task<ServiceResult> CreateAsync(int businessId, PackageFormViewModel model);
        Task<ServiceResult> UpdateAsync(int businessId, PackageFormViewModel model);
        Task<ServiceResult> CloseAsync(int businessId, int packageId);
        Task<ServiceResult> DeleteAsync(int businessId, int packageId);
    }
}
