using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.ViewComponents
{
    /// <summary>
    /// Aktif kategorileri filtre çipleri olarak listeler. Kategoriler Admin panelinden yönetildiği için admin'in eklediği
    /// ya da pasif yaptığı kategori anında public sitede değişir (ister #6).
    /// ViewComponent: kendi verisini kendisi çeken, controller'dan bağımsız, tekrar kullanılabilir küçük bir View parçası.
    /// Kullanım: @await Component.InvokeAsync("CategoryMenu", new { selected = "pastane" })
    /// </summary>
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly ICategoryService _categories;

        public CategoryMenuViewComponent(ICategoryService categories)
        {
            _categories = categories;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? selected = null)
        {
            var items = await _categories.GetActiveAsync(selected);
            ViewBag.Selected = selected;
            return View(items);
        }
    }
}
