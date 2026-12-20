using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class DashboardController : AdminAreaController
    {
        private readonly IDashboardService _dashboard;

        public DashboardController(IDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        public async Task<IActionResult> Index() => View(await _dashboard.GetAdminDashboardAsync());
    }
}
