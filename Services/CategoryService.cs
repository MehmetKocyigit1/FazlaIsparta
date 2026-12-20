using System.Globalization;
using System.Text;
using FazlaISPARTA.Data;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Home;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<CategoryMenuItemViewModel>> GetActiveAsync(string? selectedSlug = null)
        {
            return await _db.Categories.AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                .Select(c => new CategoryMenuItemViewModel
                {
                    Name = c.Name,
                    Slug = c.Slug,
                    IconClass = c.IconClass,
                    IsSelected = c.Slug == selectedSlug
                })
                .ToListAsync();
        }

        public Task<List<CategoryListItemViewModel>> GetAllAsync() =>
            _db.Categories.AsNoTracking()
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                .Select(c => new CategoryListItemViewModel
                {
                    Id = c.Id, Name = c.Name, Slug = c.Slug, IconClass = c.IconClass,
                    DisplayOrder = c.DisplayOrder, IsActive = c.IsActive, PackageCount = c.Packages.Count
                })
                .ToListAsync();

        public async Task<CategoryFormViewModel?> GetFormAsync(int id)
        {
            var c = await _db.Categories.FindAsync(id);
            return c == null ? null : new CategoryFormViewModel
            {
                Id = c.Id, Name = c.Name, IconClass = c.IconClass, DisplayOrder = c.DisplayOrder, IsActive = c.IsActive
            };
        }

        public async Task<ServiceResult> SaveAsync(CategoryFormViewModel model)
        {
            var slug = Slugify(model.Name);
            if (await _db.Categories.AnyAsync(c => c.Slug == slug && c.Id != model.Id))
                return ServiceResult.Fail("Bu isimde bir kategori zaten var.");

            Category? category;
            if (model.Id.HasValue)
            {
                category = await _db.Categories.FindAsync(model.Id.Value);
                if (category == null) return ServiceResult.Fail("Kategori bulunamadı.");
            }
            else
            {
                category = new Category();
                _db.Categories.Add(category);
            }

            category.Name = model.Name.Trim();
            category.Slug = slug;
            category.IconClass = model.IconClass;
            category.DisplayOrder = model.DisplayOrder;
            category.IsActive = model.IsActive;

            await _db.SaveChangesAsync();
            return ServiceResult.Ok(model.Id.HasValue ? "Kategori güncellendi." : "Kategori eklendi.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category == null) return ServiceResult.Fail("Kategori bulunamadı.");

            if (await _db.Packages.AnyAsync(p => p.CategoryId == id))
                return ServiceResult.Fail("Bu kategoride paketler olduğu için silinemez. Bunun yerine pasif yapabilirsiniz.");

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Kategori silindi.");
        }

        /// <summary>"Ev Yemekleri" → "ev-yemekleri", "Fırın" → "firin"</summary>
        public static string Slugify(string text)
        {
            var map = new Dictionary<char, string>
            {
                ['ç'] = "c", ['ğ'] = "g", ['ı'] = "i", ['ö'] = "o", ['ş'] = "s", ['ü'] = "u",
                ['Ç'] = "c", ['Ğ'] = "g", ['İ'] = "i", ['Ö'] = "o", ['Ş'] = "s", ['Ü'] = "u"
            };
            var sb = new StringBuilder();
            foreach (var ch in text.Trim())
            {
                if (map.TryGetValue(ch, out var rep)) sb.Append(rep);
                else if (char.IsLetterOrDigit(ch)) sb.Append(char.ToLower(ch, CultureInfo.InvariantCulture));
                else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
            }
            return sb.ToString().Trim('-');
        }
    }
}
