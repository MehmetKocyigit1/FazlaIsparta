using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    [Authorize(Roles = AppRoles.User)]
    public class FavoritesController : Controller
    {
        private readonly IFavoriteService _favorites;

        public FavoritesController(IFavoriteService favorites)
        {
            _favorites = favorites;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index() => View(await _favorites.GetMyFavoritesAsync(UserId));

        /// <summary>AJAX: favoriye ekle/çıkar. Dönüş JSON: { success, message, isFavorite }</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int businessId)
        {
            var result = await _favorites.ToggleAsync(UserId, businessId);
            return Json(new { success = result.Success, message = result.Message, isFavorite = result.Data });
        }
    }
}
