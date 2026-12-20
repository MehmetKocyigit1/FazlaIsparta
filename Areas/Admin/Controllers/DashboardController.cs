using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    // [Area] attribute'u bu controller'ın "Admin" area'sına ait olduğunu belirtir (ister #21).
    // Aşama 3'te [Authorize(Roles = "Admin")] eklenecek.
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
