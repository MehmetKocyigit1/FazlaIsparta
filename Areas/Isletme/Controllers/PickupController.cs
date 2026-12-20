using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    /// <summary>Teslim kodu doğrulama ekranı.</summary>
    public class PickupController : BusinessAreaController
    {
        private readonly IReservationService _reservations;

        public PickupController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        public IActionResult Index() => View();

        /// <summary>AJAX: POST /Isletme/Pickup/Verify (code). Dönüş JSON: { success, message, customer, package }</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(string code)
        {
            return Json(await _reservations.VerifyPickupCodeAsync(BusinessId, code));
        }
    }
}
