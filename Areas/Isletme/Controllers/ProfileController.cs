using FazlaISPARTA.Services;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Businesses;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    /// <summary>İşletme profili ve haftalık açılış saatleri.</summary>
    public class ProfileController : BusinessAreaController
    {
        private readonly IBusinessService _businesses;

        public ProfileController(IBusinessService businesses)
        {
            _businesses = businesses;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _businesses.GetProfileAsync(BusinessId);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(BusinessProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await RefillAsync(model);
                return View(model);
            }

            var result = await _businesses.UpdateProfileAsync(BusinessId, model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await RefillAsync(model);
                return View(model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        private async Task RefillAsync(BusinessProfileViewModel model)
        {
            var current = await _businesses.GetProfileAsync(BusinessId);
            model.LogoPath = current?.LogoPath;
            model.IsApproved = current?.IsApproved ?? false;
            model.Districts = BusinessService.DistrictOptions();
            foreach (var h in model.Hours)
                h.DayName = Helpers.BusinessHoursHelper.DayName(h.DayOfWeek);
        }
    }
}
