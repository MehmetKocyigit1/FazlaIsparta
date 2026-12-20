using System.Globalization;
using FazlaISPARTA.BackgroundServices;
using FazlaISPARTA.Data;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Services;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =========================================================
            // Dependency Injection (DI) kayıtları – ister #15
            // Controller'lar ve servisler ihtiyaç duydukları nesneleri constructor'dan ister; burada hangi interface için
            // hangi sınıfın, hangi ömürle (Scoped/Singleton/Hosted) verileceğini tanımlıyoruz.
            // =========================================================

            // EF Core + SQL Server (Code First). Bağlantı cümlesi appsettings.json → ConnectionStrings:DefaultConnection
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ASP.NET Core Identity: kullanıcı, rol, şifre özeti, cookie ile oturum (Authentication – ister #22)
            builder.Services
                .AddIdentity<AppUser, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 6;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                    options.User.RequireUniqueEmail = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddErrorDescriber<TurkishIdentityErrorDescriber>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

            // Authorization – ister #23: roller ([Authorize(Roles=...)]) + özel "ApprovedBusiness" policy'si
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(AppPolicies.ApprovedBusiness, policy =>
                {
                    policy.RequireRole(AppRoles.Business);
                    policy.AddRequirements(new ApprovedBusinessRequirement());
                });
            });
            builder.Services.AddScoped<IAuthorizationHandler, ApprovedBusinessHandler>();

            // Uygulama servisleri (iş mantığı). Scoped: her HTTP isteği için bir örnek (DbContext ile aynı ömür).
            builder.Services.AddSingleton<ITimeService, TimeService>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
            builder.Services.AddScoped<IFaqService, FaqService>();
            builder.Services.AddScoped<IPackageService, PackageService>();
            builder.Services.AddScoped<IBusinessService, BusinessService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<IFavoriteService, FavoriteService>();
            builder.Services.AddScoped<IImpactService, ImpactService>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IUserAdminService, UserAdminService>();
            builder.Services.AddScoped<IStudentService, StudentService>();

            // Arka plan görevi (5 dakikada bir süresi geçen paket/rezervasyonları işler)
            builder.Services.AddHostedService<PackageExpirationService>();

            // AJAX isteklerinde AntiForgery token'ı bu header ile gelir (site.js / panel.js gönderir).
            builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Kültür: Türkçe. Ondalık ayırıcı nokta olarak ayarlanır çünkü <input type="number"> her tarayıcıda "12.50" gönderir;
            // aksi halde Türkçe kültürde "12.50" sayısı 1250 olarak okunur. Fiyatlar ekranda yine Türkçe biçimde gösterilir.
            var culture = (CultureInfo)CultureInfo.GetCultureInfo("tr-TR").Clone();
            culture.NumberFormat.NumberDecimalSeparator = ".";
            culture.NumberFormat.NumberGroupSeparator = "";
            culture.NumberFormat.CurrencyDecimalSeparator = ".";
            culture.NumberFormat.CurrencyGroupSeparator = "";
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(culture),
                SupportedCultures = new[] { culture },
                SupportedUICultures = new[] { culture },
                RequestCultureProviders = new List<IRequestCultureProvider>()
            });

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Area rotası, varsayılan rotadan ÖNCE tanımlanmalı. Örnek: /Admin/Categories/Edit/3
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Açılışta migration'ları uygula ve başlangıç verisini ekle.
            await SeedData.InitializeAsync(app.Services);

            await app.RunAsync();
        }
    }
}
