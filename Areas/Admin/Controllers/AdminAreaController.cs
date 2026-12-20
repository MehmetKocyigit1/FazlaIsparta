using FazlaISPARTA.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    /// <summary>Admin area'sındaki tüm controller'ların atası: [Area("Admin")] + sadece Admin rolü.</summary>
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public abstract class AdminAreaController : Controller
    {
        /// <summary>AJAX işlemleri için ortak JSON cevabı.</summary>
        protected JsonResult JsonResult(ViewModels.Shared.ServiceResult result) =>
            Json(new { success = result.Success, message = result.Message });
    }
}
