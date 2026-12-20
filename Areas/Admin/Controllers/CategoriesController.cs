using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class CategoriesController : AdminAreaController
    {
        private readonly ICategoryService _categories;

        public CategoriesController(ICategoryService categories)
        {
            _categories = categories;
        }

        /// <summary>Formdaki ikon açılır listesi (Html.DropDownListFor ile kullanılır).</summary>
        private static readonly (string Css, string Name)[] Icons =
        {
            ("bi-basket2", "Sepet"), ("bi-cake2", "Pasta"), ("bi-cup-hot", "Kahve"), ("bi-egg-fried", "Yemek"),
            ("bi-cookie", "Kurabiye"), ("bi-bag", "Çanta"), ("bi-shop", "Dükkan"), ("bi-apple", "Meyve"),
            ("bi-cup-straw", "İçecek"), ("bi-fire", "Izgara"), ("bi-flower1", "Çiçek"), ("bi-box-seam", "Kutu")
        };

        private static IEnumerable<SelectListItem> IconOptions(string? selected) =>
            Icons.Select(i => new SelectListItem($"{i.Name} ({i.Css})", i.Css, i.Css == selected));

        public async Task<IActionResult> Index() => View(await _categories.GetAllAsync());

        public IActionResult Create() => View("Form", new CategoryFormViewModel { IconOptions = IconOptions(null) });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormViewModel model)
        {
            model.Id = null;
            return await SaveAsync(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _categories.GetFormAsync(id);
            if (model == null) return NotFound();
            model.IconOptions = IconOptions(model.IconClass);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
        {
            model.Id = id;
            return await SaveAsync(model);
        }

        private async Task<IActionResult> SaveAsync(CategoryFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _categories.SaveAsync(model);
                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }
            model.IconOptions = IconOptions(model.IconClass);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) => JsonResult(await _categories.DeleteAsync(id));
    }
}
