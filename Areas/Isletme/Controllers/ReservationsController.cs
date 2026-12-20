using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    public class ReservationsController : BusinessAreaController
    {
        private readonly IReservationService _reservations;

        public ReservationsController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        public IActionResult Index() => View();

        /// <summary>DataTables server-side endpoint'i: sadece bu işletmenin paketlerine ait rezervasyonlar.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data([FromBody] DataTablesRequest request)
        {
            return Json(await _reservations.GetBusinessTableAsync(BusinessId, request));
        }
    }
}
