using System.Diagnostics;
using FazlaISPARTA.Models;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnnouncementService _announcements;

        public HomeController(IAnnouncementService announcements)
        {
            _announcements = announcements;
        }

        public async Task<IActionResult> Index()
        {
            // Duyurular admin panelinden yönetilir (ister #6). Paketler, kategoriler ve etki sayacı ViewComponent'lerden gelir.
            var model = new HomeViewModel { Announcements = await _announcements.GetActiveAsync() };
            return View(model);
        }

        public IActionResult About() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>404, 403 gibi durum kodları için Türkçe sayfa.</summary>
        [Route("Home/StatusCode")]
        public IActionResult StatusCodePage(int code)
        {
            ViewBag.Code = code;
            return View("StatusCode");
        }
    }
}
