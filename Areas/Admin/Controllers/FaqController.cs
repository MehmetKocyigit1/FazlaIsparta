using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class FaqController : AdminAreaController
    {
        private readonly IFaqService _faq;

        public FaqController(IFaqService faq)
        {
            _faq = faq;
        }

        public async Task<IActionResult> Index() => View(await _faq.GetAllAsync());

        public IActionResult Create() => View("Form", new FaqFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FaqFormViewModel model)
        {
            model.Id = null;
            return await SaveAsync(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _faq.GetFormAsync(id);
            return model == null ? NotFound() : View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FaqFormViewModel model)
        {
            model.Id = id;
            return await SaveAsync(model);
        }

        private async Task<IActionResult> SaveAsync(FaqFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _faq.SaveAsync(model);
                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) => JsonResult(await _faq.DeleteAsync(id));
    }
}
