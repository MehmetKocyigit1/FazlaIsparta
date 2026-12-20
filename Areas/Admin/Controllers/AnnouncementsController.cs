using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    /// <summary>Ana sayfa duyuruları / banner'ları. Burada yapılan değişiklik ana sayfada hemen görünür (ister #6).</summary>
    public class AnnouncementsController : AdminAreaController
    {
        private readonly IAnnouncementService _announcements;

        public AnnouncementsController(IAnnouncementService announcements)
        {
            _announcements = announcements;
        }

        public async Task<IActionResult> Index() => View(await _announcements.GetAllAsync());

        public IActionResult Create() => View("Form", new AnnouncementFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnnouncementFormViewModel model)
        {
            model.Id = null;
            return await SaveAsync(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _announcements.GetFormAsync(id);
            return model == null ? NotFound() : View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnnouncementFormViewModel model)
        {
            model.Id = id;
            return await SaveAsync(model);
        }

        private async Task<IActionResult> SaveAsync(AnnouncementFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _announcements.SaveAsync(model);
                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }
            if (model.Id.HasValue)
                model.ImagePath = (await _announcements.GetFormAsync(model.Id.Value))?.ImagePath;
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) => JsonResult(await _announcements.DeleteAsync(id));
    }
}
