using FazlaISPARTA.Data;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Services;
using FazlaISPARTA.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    /// <summary>Kayıt, giriş ve çıkış. Kimlik doğrulama ASP.NET Core Identity ile cookie tabanlı yapılır.</summary>
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext _db;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, AppDbContext db)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "E-posta ya da şifre hatalı.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Lütfen birkaç dakika sonra tekrar deneyin.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "E-posta ya da şifre hatalı.");
                return View(model);
            }

            // Açık yönlendirme (open redirect) saldırısına karşı sadece site içi adreslere dönülür.
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return await RedirectByRoleAsync(user);
        }

        private async Task<IActionResult> RedirectByRoleAsync(AppUser user)
        {
            if (await _userManager.IsInRoleAsync(user, AppRoles.Admin))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            if (await _userManager.IsInRoleAsync(user, AppRoles.Business))
                return RedirectToAction("Index", "Dashboard", new { area = "Isletme" });
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register(AccountType type = AccountType.User)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel { AccountType = type, Districts = BusinessService.DistrictOptions() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            model.Districts = BusinessService.DistrictOptions();
            if (model.AccountType == AccountType.Business && model.District != null && !Districts.All.Contains(model.District))
                ModelState.AddModelError(nameof(model.District), "Geçerli bir ilçe seçin.");

            // Server side validation (ister #13): DataAnnotations + IValidatableObject sonuçları ModelState'te toplanır.
            if (!ModelState.IsValid) return View(model);

            var user = new AppUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim()
            };

            // Kullanıcı ve (varsa) işletme kaydı birlikte ya hep ya hiç olsun diye transaction kullanılır.
            await using var transaction = await _db.Database.BeginTransactionAsync();

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            if (model.AccountType == AccountType.Business)
            {
                await _userManager.AddToRoleAsync(user, AppRoles.Business);
                _db.Businesses.Add(new Business
                {
                    OwnerUserId = user.Id,
                    Name = model.BusinessName!.Trim(),
                    District = model.District!,
                    Address = model.Address!.Trim(),
                    Phone = model.Phone!.Trim(),
                    IsApproved = false // Admin onaylayana kadar ilan açamaz.
                });
                await _db.SaveChangesAsync();
            }
            else
            {
                await _userManager.AddToRoleAsync(user, AppRoles.User);
            }

            await transaction.CommitAsync();
            await _signInManager.SignInAsync(user, isPersistent: false);

            if (model.AccountType == AccountType.Business)
            {
                TempData["Success"] = "İşletme hesabınız oluşturuldu. Yönetici onayından sonra paket ilanı açabileceksiniz.";
                return RedirectToAction("Index", "Dashboard", new { area = "Isletme" });
            }

            TempData["Success"] = "Hoş geldiniz! Artık paket rezerve edebilirsiniz.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}
