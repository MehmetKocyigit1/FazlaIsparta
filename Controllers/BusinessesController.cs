using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    public class BusinessesController : Controller
    {
        private readonly IBusinessService _businesses;

        public BusinessesController(IBusinessService businesses)
        {
            _businesses = businesses;
        }

        public async Task<IActionResult> Index(string? district)
        {
            ViewBag.District = district;
            ViewBag.Districts = Districts.All;
            return View(await _businesses.GetApprovedAsync(district));
        }

        public async Task<IActionResult> Details(int id)
        {
            var isUser = User.IsInRole(AppRoles.User);
            var userId = isUser ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
            var model = await _businesses.GetDetailsAsync(id, userId, canFavorite: isUser);
            if (model == null) return NotFound();
            return View(model);
        }
    }
}
