using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Packages;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    public class PackagesController : BusinessAreaController
    {
        private readonly IPackageService _packages;
        private readonly ICategoryService _categories;
        private readonly ITimeService _time;

        public PackagesController(IPackageService packages, ICategoryService categories, ITimeService time)
        {
            _packages = packages;
            _categories = categories;
            _time = time;
        }

        public async Task<IActionResult> Index([FromServices] IBusinessService businesses)
        {
            ViewBag.IsApproved = await businesses.IsApprovedByOwnerAsync(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier)!);
            return View();
        }

        /// <summary>DataTables server-side endpoint'i. POST /Isletme/Packages/Data (JSON body)</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data([FromBody] DataTablesRequest request)
        {
            return Json(await _packages.GetBusinessTableAsync(BusinessId, request));
        }

        // Paket oluşturma ve düzenleme sadece onaylı işletmelere açık (ApprovedBusiness policy'si).
        [Authorize(Policy = AppPolicies.ApprovedBusiness)]
        public async Task<IActionResult> Create()
        {
            var start = _time.LocalNow.Date.AddHours(Math.Max(_time.LocalNow.Hour + 1, 18));
            var model = new PackageFormViewModel
            {
                PickupStart = start,
                PickupEnd = start.AddHours(1),
                TotalQuantity = 5
            };
            await FillCategoriesAsync(model);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPolicies.ApprovedBusiness)]
        public async Task<IActionResult> Create(PackageFormViewModel model)
        {
            model.Id = null;
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync(model);
                return View("Form", model);
            }

            var result = await _packages.CreateAsync(BusinessId, model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await FillCategoriesAsync(model);
                return View("Form", model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPolicies.ApprovedBusiness)]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _packages.GetFormAsync(BusinessId, id);
            if (model == null) return NotFound();
            await FillCategoriesAsync(model);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPolicies.ApprovedBusiness)]
        public async Task<IActionResult> Edit(int id, PackageFormViewModel model)
        {
            model.Id = id;
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync(model);
                return View("Form", model);
            }

            var result = await _packages.UpdateAsync(BusinessId, model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await FillCategoriesAsync(model);
                return View("Form", model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        /// <summary>AJAX: paketi satışa kapat.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id)
        {
            var result = await _packages.CloseAsync(BusinessId, id);
            return Json(new { success = result.Success, message = result.Message });
        }

        /// <summary>AJAX: paketi sil (rezervasyonu yoksa).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _packages.DeleteAsync(BusinessId, id);
            return Json(new { success = result.Success, message = result.Message });
        }

        private async Task FillCategoriesAsync(PackageFormViewModel model)
        {
            var categories = await _categories.GetAllAsync();
            model.Categories = categories
                .Where(c => c.IsActive || c.Id == model.CategoryId)
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()));
        }
    }
}
