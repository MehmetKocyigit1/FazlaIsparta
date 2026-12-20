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
        public IActionResult Login(string? returnUrl = null, AccountType type = AccountType.User)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl, AccountType = type });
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

            // Önce sadece şifre kontrol edilir (hatalı denemeler kilit sayacına işlenir), oturum henüz açılmaz.
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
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

            // Seçilen sekme ile hesabın türü uyuşmalı (admin iki sekmeden de girebilir).
            bool isAdmin = await _userManager.IsInRoleAsync(user, AppRoles.Admin);
            bool isBusiness = await _userManager.IsInRoleAsync(user, AppRoles.Business);
            if (!isAdmin && model.AccountType == AccountType.Business && !isBusiness)
            {
                ModelState.AddModelError(string.Empty, "Bu hesap bir işletme hesabı değil. Lütfen \"Kullanıcı\" sekmesinden giriş yapın.");
                return View(model);
            }
            if (!isAdmin && model.AccountType == AccountType.User && isBusiness)
            {
                ModelState.AddModelError(string.Empty, "Bu bir işletme hesabı. Lütfen \"İşletme\" sekmesinden giriş yapın.");
                return View(model);
            }

            await _signInManager.SignInAsync(user, model.RememberMe);

            // Öğrenci doğrulaması girişten sonra istenir: doğrulanmamış kullanıcıya bu tarayıcıda bir kez sorulur.
            if (await _userManager.IsInRoleAsync(user, AppRoles.User) && !user.IsStudentVerified && !Request.Cookies.ContainsKey(StudentPromptCookie))
            {
                Response.Cookies.Append(StudentPromptCookie, "1", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30), HttpOnly = true, IsEssential = true });
                var back = !string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : null;
                return RedirectToAction("Index", "Student", new { afterLogin = true, returnUrl = back });
            }

            // Açık yönlendirme (open redirect) saldırısına karşı sadece site içi adreslere dönülür.
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return await RedirectByRoleAsync(user);
        }

        private const string StudentPromptCookie = "fi-student-asked";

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

            // Kayıttan sonra oturum açıldı; öğrenciyse okul e-postasıyla doğrulamasını önerelim.
            Response.Cookies.Append(StudentPromptCookie, "1", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30), HttpOnly = true, IsEssential = true });
            TempData["Success"] = "Hoş geldiniz! Artık paket rezerve edebilirsiniz.";
            return RedirectToAction("Index", "Student", new { afterLogin = true });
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
