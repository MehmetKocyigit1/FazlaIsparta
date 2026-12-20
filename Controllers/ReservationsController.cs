using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    /// <summary>Kullanıcının rezervasyon işlemleri. Sadece "User" rolü erişebilir (ister #23).</summary>
    [Authorize(Roles = AppRoles.User)]
    public class ReservationsController : Controller
    {
        private readonly IReservationService _reservations;

        public ReservationsController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>Rezervasyonlarım: aktif ve geçmiş rezervasyonlar.</summary>
        public async Task<IActionResult> Index()
        {
            return View(await _reservations.GetMyReservationsAsync(UserId));
        }

        /// <summary>
        /// AJAX: paket rezerve et. POST /Reservations/Create  (body: packageId, header: RequestVerificationToken)
        /// Dönüş JSON: { success, message, pickupCode, remaining }
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int packageId)
        {
            var result = await _reservations.ReserveAsync(UserId, packageId);
            return Json(result);
        }

        /// <summary>AJAX: rezervasyon iptali. Dönüş JSON: { success, message }</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _reservations.CancelAsync(UserId, id);
            return Json(new { success = result.Success, message = result.Message });
        }

        /// <summary>Puan verme formu (normal form POST, sonuç SweetAlert ile gösterilir).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Index));
            }

            var result = await _reservations.AddReviewAsync(UserId, model);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
