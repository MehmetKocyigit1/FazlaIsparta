using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class ReservationsController : AdminAreaController
    {
        private readonly IReservationService _reservations;

        public ReservationsController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data([FromBody] DataTablesRequest request) => Json(await _reservations.GetAdminTableAsync(request));
    }
}
