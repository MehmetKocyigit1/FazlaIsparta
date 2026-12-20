using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class BusinessesController : AdminAreaController
    {
        private readonly IBusinessService _businesses;

        public BusinessesController(IBusinessService businesses)
        {
            _businesses = businesses;
        }

        public IActionResult Index(string? status)
        {
            ViewBag.Status = status;
            return View();
        }

        /// <summary>DataTables server-side endpoint'i. status: pending | approved | (boş: hepsi)</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data([FromBody] DataTablesRequest request, [FromQuery] string? status)
        {
            return Json(await _businesses.GetAdminTableAsync(request, status));
        }

        /// <summary>AJAX: işletmeyi onayla. Onaylanan işletme ve paketleri public sitede görünür (ister #6).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id) => JsonResult(await _businesses.SetApprovalAsync(id, true));

        /// <summary>AJAX: onayı reddet / kaldır.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id) => JsonResult(await _businesses.SetApprovalAsync(id, false));
    }
}
