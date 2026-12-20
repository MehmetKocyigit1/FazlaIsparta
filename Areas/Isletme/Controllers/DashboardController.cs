using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    // [Area] attribute'u bu controller'ın "Isletme" area'sına ait olduğunu belirtir (ister #21).
    // Aşama 3'te [Authorize(Roles = "Business")] ve ApprovedBusiness policy eklenecek.
    [Area("Isletme")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
