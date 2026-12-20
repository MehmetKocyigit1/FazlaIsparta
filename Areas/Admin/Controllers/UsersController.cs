using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Areas.Admin.Controllers
{
    public class UsersController : AdminAreaController
    {
        private readonly IUserAdminService _users;

        public UsersController(IUserAdminService users)
        {
            _users = users;
        }

        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data([FromBody] DataTablesRequest request) => Json(await _users.GetTableAsync(request));

        /// <summary>AJAX: rezervasyon yasağını kaldır.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unban(string id) => JsonResult(await _users.UnbanAsync(id));
    }
}
