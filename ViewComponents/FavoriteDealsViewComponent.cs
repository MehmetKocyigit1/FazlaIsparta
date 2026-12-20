using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.ViewComponents
{
    /// <summary>Ekstra özellik: ana sayfada kullanıcının favori işletmelerinin aktif paketleri ("Favorilerinden").</summary>
    public class FavoriteDealsViewComponent : ViewComponent
    {
        private readonly IPackageService _packages;

        public FavoriteDealsViewComponent(IPackageService packages)
        {
            _packages = packages;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            if (!UserClaimsPrincipal.IsInRole(AppRoles.User))
                return Content(string.Empty);

            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var deals = await _packages.GetFavoriteDealsAsync(userId, count);
            return View(deals);
        }
    }
}
