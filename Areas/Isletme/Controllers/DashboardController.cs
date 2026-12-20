using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    public class DashboardController : BusinessAreaController
    {
        private readonly IDashboardService _dashboard;

        public DashboardController(IDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _dashboard.GetBusinessDashboardAsync(BusinessId));
        }
    }
}
