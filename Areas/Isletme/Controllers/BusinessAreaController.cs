using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FazlaISPARTA.Areas.Isletme.Controllers
{
    /// <summary>
    /// İşletme area'sındaki tüm controller'ların ortak atası.
    /// [Area] ve [Authorize(Roles = "Business")] burada bir kez yazılır, alt sınıflara miras geçer.
    /// Her istekte giriş yapan kullanıcının işletme Id'si bulunur; servisler sorgularını bu Id ile sınırlar
    /// (bir işletme başka bir işletmenin verisini URL'deki Id'yi değiştirerek göremez).
    /// </summary>
    [Area("Isletme")]
    [Authorize(Roles = AppRoles.Business)]
    public abstract class BusinessAreaController : Controller
    {
        protected int BusinessId { get; private set; }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var businesses = HttpContext.RequestServices.GetRequiredService<IBusinessService>();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var id = userId == null ? null : await businesses.GetIdByOwnerAsync(userId);

            if (id == null)
            {
                context.Result = Forbid();
                return;
            }

            BusinessId = id.Value;
            await next();
        }
    }
}
