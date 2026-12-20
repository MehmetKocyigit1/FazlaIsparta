using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace FazlaISPARTA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC: Controller + View desteği.
            builder.Services.AddControllersWithViews();

            // Not: DbContext, Identity ve servis kayıtları sonraki aşamalarda buraya eklenecek (DI, ister #15).

            var app = builder.Build();

            // Uygulamanın kültürü Türkçe: tarih, sayı ve para birimi biçimleri "tr-TR" olur.
            var turkish = new CultureInfo("tr-TR");
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(turkish),
                SupportedCultures = new[] { turkish },
                SupportedUICultures = new[] { turkish }
            });

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Area rotası, varsayılan rotadan ÖNCE tanımlanmalı.
            // Örnek: /Admin/Dashboard/Index, /Isletme/Dashboard/Index
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
