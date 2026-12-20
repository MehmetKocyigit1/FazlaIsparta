using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.ViewComponents
{
    /// <summary>
    /// Navbar'da giriş yapan kullanıcının aktif rezervasyon sayısını ve en yakın teslim saatini gösterir.
    /// Sadece "User" rolündeki kullanıcılar için içerik üretir.
    /// </summary>
    public class ActiveReservationViewComponent : ViewComponent
    {
        private readonly IReservationService _reservations;

        public ActiveReservationViewComponent(IReservationService reservations)
        {
            _reservations = reservations;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!UserClaimsPrincipal.IsInRole(AppRoles.User))
                return Content(string.Empty);

            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return View(await _reservations.GetActiveSummaryAsync(userId));
        }
    }
}
