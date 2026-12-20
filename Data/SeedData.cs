using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Data
{
    /// <summary>
    /// Uygulama açılışında çalışır: bekleyen migration'ları uygular ve veritabanı boşsa başlangıç verisini ekler.
    /// Her adım "zaten var mı?" diye kontrol ettiği için tekrar tekrar çalışması sorun çıkarmaz.
    /// </summary>
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;

            var db = sp.GetRequiredService<AppDbContext>();
            var userManager = sp.GetRequiredService<UserManager<AppUser>>();
            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var config = sp.GetRequiredService<IConfiguration>();
            var time = sp.GetRequiredService<ITimeService>();

            // Migration'ları uygula (veritabanı yoksa oluşturur). Yayın ortamında da aynı şekilde çalışır.
            await db.Database.MigrateAsync();

            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager, config);
            await SeedCategoriesAsync(db);
            await SeedContentAsync(db);
            await SeedDemoDataAsync(db, userManager, time);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { AppRoles.Admin, AppRoles.Business, AppRoles.User })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private static async Task SeedAdminAsync(UserManager<AppUser> userManager, IConfiguration config)
        {
            var email = config["AdminUser:Email"] ?? "admin@fazlaisparta.com";
            var password = config["AdminUser:Password"] ?? "Admin123!";
            var fullName = config["AdminUser:FullName"] ?? "Site Yöneticisi";

            if (await userManager.FindByEmailAsync(email) != null) return;

            var admin = new AppUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        }

        private static async Task SeedCategoriesAsync(AppDbContext db)
        {
            if (await db.Categories.AnyAsync()) return;

            db.Categories.AddRange(
                new Category { Name = "Fırın", Slug = "firin", IconClass = "bi-basket2", DisplayOrder = 1 },
                new Category { Name = "Pastane", Slug = "pastane", IconClass = "bi-cake2", DisplayOrder = 2 },
                new Category { Name = "Kafe", Slug = "kafe", IconClass = "bi-cup-hot", DisplayOrder = 3 },
                new Category { Name = "Restoran", Slug = "restoran", IconClass = "bi-egg-fried", DisplayOrder = 4 },
                new Category { Name = "Tatlı", Slug = "tatli", IconClass = "bi-cookie", DisplayOrder = 5 },
                new Category { Name = "Diğer", Slug = "diger", IconClass = "bi-bag", DisplayOrder = 6 });
            await db.SaveChangesAsync();
        }

        private static async Task SeedContentAsync(AppDbContext db)
        {
            if (!await db.Announcements.AnyAsync())
            {
                db.Announcements.AddRange(
                    new Announcement
                    {
                        Title = "Fazla Isparta yayında!",
                        Content = "Gün sonu paketlerini yarı fiyatına ayırt, israfı birlikte azaltalım.",
                        DisplayOrder = 1
                    },
                    new Announcement
                    {
                        Title = "Bu hafta 3 yeni işletme katıldı",
                        Content = "Gülbahçe Fırını, Lavanta Pastanesi ve Kampüs Kahve artık Fazla Isparta'da.",
                        DisplayOrder = 2
                    });
            }

            if (!await db.FaqItems.AnyAsync())
            {
                db.FaqItems.AddRange(
                    new FaqItem { DisplayOrder = 1, Question = "Sürpriz paket nedir?", Answer = "İşletmenin gün sonunda kalan, tazeliğini koruyan ürünlerinden hazırladığı pakettir. İçeriği güne göre değişir, bu yüzden sürprizdir." },
                    new FaqItem { DisplayOrder = 2, Question = "Ödemeyi nasıl yapıyorum?", Answer = "Sitede online ödeme yoktur. Paketi teslim alırken ödemeyi doğrudan işletmeye yaparsınız." },
                    new FaqItem { DisplayOrder = 3, Question = "Teslim kodu ne işe yarar?", Answer = "Rezervasyon yaptığınızda 6 haneli bir kod alırsınız. Teslim saatinde işletmeye bu kodu söylersiniz, işletme kodu panelinden doğrular." },
                    new FaqItem { DisplayOrder = 4, Question = "Rezervasyonumu iptal edebilir miyim?", Answer = "Evet. Teslim saatinin başlamasına en az 1 saat varsa Rezervasyonlarım sayfasından iptal edebilirsiniz." },
                    new FaqItem { DisplayOrder = 5, Question = "Paketi almaya gitmezsem ne olur?", Answer = "Gelinmeyen rezervasyonlar kaydedilir. 3 kez gelmezseniz hesabınız 7 gün boyunca yeni rezervasyon yapamaz." });
            }

            await db.SaveChangesAsync();
        }

        /// <summary>Örnek işletmeler, örnek paketler ve bir öğrenci hesabı. Sunum ve test için.</summary>
        private static async Task SeedDemoDataAsync(AppDbContext db, UserManager<AppUser> userManager, ITimeService time)
        {
            if (await db.Businesses.AnyAsync()) return;

            var categories = await db.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id);

            var demoBusinesses = new[]
            {
                new { Email = "firin@fazlaisparta.com", Owner = "Ahmet Yılmaz", Name = "Gülbahçe Fırını", District = "Merkez",
                      Address = "Gülbahçe Mah. 102. Cad. No:14", Phone = "0246 222 11 22",
                      Description = "1985'ten beri taş fırında ekmek, simit ve poğaça.", Category = "firin" },
                new { Email = "pastane@fazlaisparta.com", Owner = "Ayşe Demir", Name = "Lavanta Pastanesi", District = "Merkez",
                      Address = "Çünür Mah. Süleyman Demirel Blv. No:45", Phone = "0246 233 44 55",
                      Description = "Günlük pasta, kurabiye ve lavantalı tatlılar.", Category = "pastane" },
                new { Email = "kafe@fazlaisparta.com", Owner = "Mert Kaya", Name = "Kampüs Kahve", District = "Merkez",
                      Address = "Çünür Mah. Kampüs Çarşısı No:3", Phone = "0246 211 66 77",
                      Description = "Kampüsün yanında kahve, sandviç ve ev yapımı kekler.", Category = "kafe" }
            };

            var nowLocal = time.LocalNow;
            var businesses = new List<Business>();

            foreach (var item in demoBusinesses)
            {
                var owner = await userManager.FindByEmailAsync(item.Email);
                if (owner == null)
                {
                    owner = new AppUser { UserName = item.Email, Email = item.Email, FullName = item.Owner, EmailConfirmed = true };
                    await userManager.CreateAsync(owner, "Isletme123!");
                    await userManager.AddToRoleAsync(owner, AppRoles.Business);
                }

                var business = new Business
                {
                    OwnerUserId = owner.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Address = item.Address,
                    District = item.District,
                    Phone = item.Phone,
                    IsApproved = true
                };

                // Haftalık saatler: her gün 08:00–22:00, pazar 10:00–20:00.
                foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
                {
                    business.Hours.Add(new BusinessHour
                    {
                        DayOfWeek = day,
                        OpenTime = day == DayOfWeek.Sunday ? new TimeSpan(10, 0, 0) : new TimeSpan(8, 0, 0),
                        CloseTime = day == DayOfWeek.Sunday ? new TimeSpan(20, 0, 0) : new TimeSpan(22, 0, 0)
                    });
                }

                businesses.Add(business);
                db.Businesses.Add(business);
            }
            await db.SaveChangesAsync();

            // Örnek paketler: teslim aralığı şu andan birkaç saat sonra başlar, böylece seed'den hemen sonra rezerve edilebilir.
            Package NewPackage(Business b, string category, string title, string desc, string? allergen,
                               decimal original, decimal discounted, int quantity, int startHours, int durationMinutes)
            {
                var startLocal = new DateTime(nowLocal.Year, nowLocal.Month, nowLocal.Day, nowLocal.Hour, 0, 0).AddHours(startHours);
                return new Package
                {
                    BusinessId = b.Id,
                    CategoryId = categories[category],
                    Title = title,
                    Description = desc,
                    AllergenInfo = allergen,
                    OriginalPrice = original,
                    DiscountedPrice = discounted,
                    TotalQuantity = quantity,
                    RemainingQuantity = quantity,
                    PickupStartUtc = time.ToUtc(startLocal),
                    PickupEndUtc = time.ToUtc(startLocal.AddMinutes(durationMinutes)),
                    ConfirmsNoExpiredItems = true,
                    Status = PackageStatus.Active
                };
            }

            // Öğrenci seçenekleri olan örnekler: öğrenci fiyatı, öğrenciye ekstra ve sadece öğrencilere özel paket.
            var eveningBread = NewPackage(businesses[0], "firin", "Akşam ekmek paketi", "Günün ekmeklerinden 3–4 çeşit, simit ve poğaça.", "Gluten, susam", 150, 60, 5, 2, 90);
            eveningBread.StudentPrice = 50;
            var sandwich = NewPackage(businesses[2], "kafe", "Sandviç + tatlı paketi", "2 sandviç ve bir dilim kek.", "Gluten, süt", 180, 70, 6, 2, 60);
            sandwich.StudentPerk = "Yanında 1 çay ikram";
            var studentMenu = NewPackage(businesses[2], "kafe", "Öğrenci menüsü: tost + ayran", "Kaşarlı tost, ayran ve günün kurabiyesi. Sadece öğrencilere.", "Gluten, süt", 110, 40, 8, 3, 90);
            studentMenu.IsStudentOnly = true;
            studentMenu.StudentPerk = "Kurabiye 2 adet";

            db.Packages.AddRange(
                eveningBread,
                NewPackage(businesses[0], "firin", "Simit & poğaça torbası", "6 adet karışık simit ve poğaça.", "Gluten, susam, süt", 90, 35, 3, 3, 60),
                NewPackage(businesses[1], "pastane", "Pasta & kurabiye kutusu", "Günün pastalarından dilimler ve kurabiye.", "Gluten, süt, yumurta, fındık", 240, 95, 4, 3, 60),
                NewPackage(businesses[1], "tatli", "Lavantalı tatlı kutusu", "Lavantalı kurabiye ve sütlü tatlı.", "Süt, yumurta", 200, 85, 2, 4, 60),
                sandwich,
                NewPackage(businesses[2], "kafe", "Kek ve kurabiye paketi", "Ev yapımı kek dilimleri ve kurabiyeler.", "Gluten, süt, yumurta", 120, 45, 3, 5, 60),
                studentMenu);

            // Örnek öğrenci hesabı
            const string studentEmail = "ogrenci@fazlaisparta.com";
            if (await userManager.FindByEmailAsync(studentEmail) == null)
            {
                var student = new AppUser { UserName = studentEmail, Email = studentEmail, FullName = "Örnek Öğrenci", EmailConfirmed = true };
                await userManager.CreateAsync(student, "Ogrenci123!");
                await userManager.AddToRoleAsync(student, AppRoles.User);
            }

            await db.SaveChangesAsync();
        }
    }
}
