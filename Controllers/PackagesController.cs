using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Packages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.Controllers
{
    public class PackagesController : Controller
    {
        private readonly IPackageService _packages;

        public PackagesController(IPackageService packages)
        {
            _packages = packages;
        }

        /// <summary>
        /// Paket listesi. Filtreler query string'den gelir: /Packages?category=pastane&district=Merkez&maxPrice=100&sort=cheapest&page=2
        /// Sayfalama sunucuda yapılır (ister #16): sadece istenen 9 paket veritabanından çekilir.
        /// </summary>
        public async Task<IActionResult> Index([FromQuery] PackageFilterViewModel filter)
        {
            if (!ModelState.IsValid) filter.MaxPrice = null;

            filter.Result = await _packages.SearchAsync(filter);
            filter.Page = filter.Result.Page;
            filter.Districts = Districts.All.Select(d => new SelectListItem(d, d, d == filter.District)).ToList();
            return View(filter);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = User.IsInRole(AppRoles.User) ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;
            var model = await _packages.GetDetailsAsync(id, userId);
            if (model == null) return NotFound();
            return View(model);
        }
    }
}
