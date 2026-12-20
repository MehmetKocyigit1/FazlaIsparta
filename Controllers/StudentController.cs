using System.Security.Claims;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    /// <summary>Öğrenci doğrulama sayfası. Sadece giriş yapmış kullanıcılar (User rolü) erişir.</summary>
    [Authorize(Roles = AppRoles.User)]
    public class StudentController : Controller
    {
        private readonly IStudentService _students;

        public StudentController(IStudentService students)
        {
            _students = students;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Index(bool afterLogin = false, string? returnUrl = null)
        {
            var model = await _students.GetStatusAsync(UserId);
            model.AfterLogin = afterLogin;
            model.ReturnUrl = returnUrl;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(StudentVerificationViewModel model)
        {
            if (!ModelState.IsValid)
                return View(await RefillAsync(model));

            var result = await _students.VerifyAsync(UserId, model.StudentEmail);
            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.StudentEmail), result.Message);
                return View(await RefillAsync(model));
            }

            TempData["Success"] = result.Message;
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);
            return RedirectToAction(nameof(Index));
        }

        private async Task<StudentVerificationViewModel> RefillAsync(StudentVerificationViewModel model)
        {
            var status = await _students.GetStatusAsync(UserId);
            model.IsVerified = status.IsVerified;
            model.VerifiedEmail = status.VerifiedEmail;
            model.VerifiedAtText = status.VerifiedAtText;
            return model;
        }
    }
}
