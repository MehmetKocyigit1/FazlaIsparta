using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Home;
using FazlaISPARTA.ViewModels.Shared;

namespace FazlaISPARTA.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryMenuItemViewModel>> GetActiveAsync(string? selectedSlug = null);
        Task<List<CategoryListItemViewModel>> GetAllAsync();
        Task<CategoryFormViewModel?> GetFormAsync(int id);
        Task<ServiceResult> SaveAsync(CategoryFormViewModel model);
        Task<ServiceResult> DeleteAsync(int id);
    }

    public interface IAnnouncementService
    {
        Task<List<AnnouncementViewModel>> GetActiveAsync();
        Task<List<AnnouncementListItemViewModel>> GetAllAsync();
        Task<AnnouncementFormViewModel?> GetFormAsync(int id);
        Task<ServiceResult> SaveAsync(AnnouncementFormViewModel model);
        Task<ServiceResult> DeleteAsync(int id);
    }

    public interface IFaqService
    {
        Task<List<FaqViewModel>> GetActiveAsync();
        Task<List<FaqListItemViewModel>> GetAllAsync();
        Task<FaqFormViewModel?> GetFormAsync(int id);
        Task<ServiceResult> SaveAsync(FaqFormViewModel model);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
