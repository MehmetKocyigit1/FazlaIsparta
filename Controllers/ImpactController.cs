using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    /// <summary>Ekstra özellik: kullanıcının kişisel etkisi ve rozetleri ("Etkim" sayfası).</summary>
    [Authorize(Roles = AppRoles.User)]
    public class ImpactController : Controller
    {
        private readonly IImpactService _impact;

        public ImpactController(IImpactService impact)
        {
            _impact = impact;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return View(await _impact.GetUserImpactAsync(userId));
        }
    }
}
