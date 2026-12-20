using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Businesses;
using FazlaISPARTA.ViewModels.Home;
using FazlaISPARTA.ViewModels.Shared;

namespace FazlaISPARTA.Services.Interfaces
{
    public interface IFavoriteService
    {
        /// <summary>Favoriye ekler ya da çıkarır. Dönen Data: işlemden sonra favoride mi?</summary>
        Task<ServiceResult<bool>> ToggleAsync(string userId, int businessId);
        Task<List<BusinessCardViewModel>> GetMyFavoritesAsync(string userId);
    }

    public interface IImpactService
    {
        /// <summary>Tahmini kurtarılan gıda: tamamlanan paket başına 0,8 kg (sabit kabul).</summary>
        const decimal KgPerPackage = 0.8m;

        Task<ImpactStatsViewModel> GetSiteStatsAsync();
        Task<UserImpactViewModel> GetUserImpactAsync(string userId);
    }

    public interface IDashboardService
    {
        Task<AdminDashboardViewModel> GetAdminDashboardAsync();
        Task<BusinessDashboardViewModel> GetBusinessDashboardAsync(int businessId);
    }

    public interface IUserAdminService
    {
        Task<DataTablesResponse<AdminUserRow>> GetTableAsync(DataTablesRequest request);
        Task<ServiceResult> UnbanAsync(string userId);
    }
}
