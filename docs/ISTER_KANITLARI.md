# İster-kanıt tablosu (Aşama 8)

Her ister için kodda nerede karşılandığı (dosya:satır) ve rapora konabilecek ekran görüntüsü. Satır numaraları `main` dalındaki bu sürüme göredir. Ekran görüntüleri `docs/ekran-goruntuleri/` klasöründedir.

**Durum özeti:** 24 isterin 23'ü kodda tamam ve gerçek SQL Server üzerinde uçtan uca test edildi. İster 5 (sitenin yayında olması) için gereken her şey hazır; yayını MonsterASP.NET hesabınızla sizin yapmanız gerekiyor (`docs/YAYIN.md`).

| # | İster | Nasıl karşılandı | Kanıt (dosya:satır) | Ekran görüntüsü |
|---|---|---|---|---|
| 1 | Proje raporu | Rapor için ER diyagramı, ister-kanıt tablosu, açıklamalar ve ekran görüntüleri hazır | `docs/ER_DIYAGRAMI.md`, `docs/ISTER_KANITLARI.md`, `docs/ACIKLAMALAR.md`, `docs/EKRAN_GORUNTULERI.md` | tümü |
| 2 | .NET 8/9/10/11 | .NET 8 (dersin kabul ettiği sürüm; ileride .NET 10'a sadece TargetFramework + paket sürümleri değiştirilerek geçilebilir) | `FazlaISPARTA.csproj:4` | – |
| 3 | MS SQL + EF Core Code First | Entity'ler → Fluent API → migration → SQL Server; seed verisi | `Program.cs:29` (UseSqlServer), `Data/AppDbContext.cs`, `Data/Migrations/20261220211602_InitialCreate.cs`, `Data/SeedData.cs:28` (MigrateAsync) | – |
| 4 | Uygulama çalışmalı | `dotnet build` 0 hata 0 uyarı; SQL Server 2022 üzerinde tüm akışlar test edildi (rezervasyon, iptal, teslim, puan, onay, CRUD, ban) | – | `ana-sayfa.png`, `paket-detay.png` |
| 5 | Site yayında | Açılışta otomatik migration + seed; production bağlantı cümlesi dosya veya ortam değişkeniyle | `Data/SeedData.cs:28`, `appsettings.Production.example.json`, `docs/YAYIN.md` | (yayından sonra canlı adres) |
| 6 | Admin değişikliği public'e yansır | İşletme onayı → public listede görünür; kategori → kategori menüsü; duyuru → ana sayfa; SSS → SSS sayfası | `Services/BusinessService.cs:269` (SetApprovalAsync), `Services/PackageService.cs:30` (sadece onaylı işletmeler), `Services/CategoryService.cs:25`, `Controllers/HomeController.cs:21`, `Services/AnnouncementService.cs:29`, `Controllers/FaqController.cs:15` | `admin-dashboard.png`, `admin-kategoriler.png`, `ana-sayfa.png`, `sss.png` |
| 7 | MVC kalıbı | İnce controller → interface'li servis → ViewModel'li view; view'larda DbContext yok | `Controllers/PackagesController.cs:27`, `Services/PackageService.cs:16`, `ViewModels/` | – |
| 8 | İstenen özellikler | Plan kapsamının tamamı + 3 ekstra (Favorilerinden, etki rozetleri, açık/kapalı saatleri) | Bu tablonun tamamı | tümü |
| 9 | Html Helper | `Html.BeginForm`, `LabelFor`, `TextBoxFor`, `DropDownListFor`, `ValidationMessageFor`, `DisplayNameFor`, `ActionLink`, `TextAreaFor` | `Areas/Admin/Views/Categories/Form.cshtml:8-23`, `Areas/Admin/Views/Categories/Index.cshtml:16,36`, `Areas/Admin/Views/Faq/Form.cshtml:18` | `admin-kategori-form.png` |
| 10 | Custom Html Helper | `Html.PriceTag`, `Html.StatusBadge`, `Html.StarRating` | `Helpers/HtmlHelperExtensions.cs:24,57,82`; kullanım `Views/Shared/_PackageCard.cshtml:36`, `Views/Reservations/Index.cshtml:35` | `paket-detay.png`, `rezervasyonlarim.png` |
| 11 | Tag Helper | `asp-for`, `asp-validation-for`, `asp-action`, `asp-area`, `asp-items`, `asp-route-*` | `Areas/Isletme/Views/Packages/Form.cshtml`, `Views/Shared/_Layout.cshtml:20` | `isletme-paket-form-dogrulama.png` |
| 12 | Custom Tag Helper | `<countdown>` (geri sayım), `<stock-badge>` ("Son 3 paket!") | `TagHelpers/CountdownTagHelper.cs:12`, `TagHelpers/StockBadgeTagHelper.cs:10`; kullanım `Views/Packages/Details.cshtml:45-46`, `Views/Shared/_PackageCard.cshtml:7` | `paket-detay.png`, `ana-sayfa.png` |
| 13 | Server side validation | DataAnnotations + `ModelState.IsValid` + 4 custom attribute + `IValidatableObject` | `Areas/Isletme/Controllers/PackagesController.cs:60`, `Validation/LessThanAttribute.cs:12`, `Validation/NotInPastAttribute.cs:11`, `Validation/DateGreaterThanAttribute.cs:11`, `Validation/MustBeTrueAttribute.cs:10`, `ViewModels/Account/AccountViewModels.cs:33` | `isletme-paket-form-dogrulama.png` |
| 14 | Client side validation | jQuery Validation Unobtrusive + custom attribute'lar için adapter | `Views/Shared/_ValidationScriptsPartial.cshtml:3-4`, `wwwroot/js/validation.js:21` | `kayit-dogrulama.png`, `admin-sss-dogrulama.png` |
| 15 | Dependency Injection | Servis interface'leri, DbContext, policy handler, BackgroundService kayıtları; constructor injection | `Program.cs:29,66,69,74,83`, `Controllers/PackagesController.cs:14` | – |
| 16 | Server side paging | `Skip/Take`, sayfa başına 9 paket, `?page=2` | `Services/PackageService.cs:92`, `ViewModels/Packages/PackageFilterViewModel.cs:10`, `Views/Packages/Index.cshtml:67` | `paketler.png` |
| 17 | jQuery | AJAX rezervasyon, iptal, favori, teslim kodu doğrulama; token header'da | `wwwroot/js/site.js:8` (ajaxSetup), `:41` (rezervasyon), `:101` (favori), `Areas/Isletme/Views/Pickup/Index.cshtml:36` | `rezervasyonlarim.png`, `isletme-teslim.png` |
| 18 | jQuery DataTables | 5 tablo, hepsi `serverSide: true` (arama/sıralama/sayfalama SQL'de) | `wwwroot/js/panel.js:37`, `Areas/Admin/Views/Businesses/Index.cshtml:24`, `Areas/Admin/Views/Users/Index.cshtml:13`, `Areas/Admin/Views/Reservations/Index.cshtml:13`, `Areas/Isletme/Views/Packages/Index.cshtml:25`, `Areas/Isletme/Views/Reservations/Index.cshtml:17`, `Services/PackageService.cs:177` | `admin-isletmeler.png`, `isletme-paketler.png` |
| 19 | SweetAlert | Tüm onay ve sonuç mesajları SweetAlert2 ile | `wwwroot/js/site.js:22`, `wwwroot/js/panel.js:68` (fiConfirmPost), `Views/Shared/_Flash.cshtml` | `yeni-isletme-dashboard.png` |
| 20 | Admin teması | AdminLTE 4, Admin ve İşletme için ayrı layout | `Views/Shared/_PanelHead.cshtml:8`, `Areas/Admin/Views/_ViewStart.cshtml:2`, `Areas/Isletme/Views/_ViewStart.cshtml:2` | `admin-dashboard.png`, `isletme-dashboard.png` |
| 21 | Area | `Areas/Admin`, `Areas/Isletme` + area route | `Areas/Admin/Controllers/AdminAreaController.cs:8`, `Areas/Isletme/Controllers/BusinessAreaController.cs:16`, `Program.cs:124` | – |
| 22 | Authentication | ASP.NET Core Identity (cookie), kayıt/giriş/çıkış, 5 hatalı denemede kilit | `Program.cs:33,119`, `Controllers/AccountController.cs:46,102,146`, `Models/Entities/AppUser.cs:9` | `kayit.png`, `kayit-isletme.png` |
| 23 | Authorization | Roller (Admin/Business/User) + `ApprovedBusiness` policy'si + sahiplik kontrolü | `Program.cs:60-66`, `Infrastructure/ApprovedBusinessRequirement.cs:17`, `Areas/Isletme/Controllers/PackagesController.cs:40`, `Areas/Admin/Controllers/AdminAreaController.cs:9`, `Areas/Isletme/Controllers/BusinessAreaController.cs:26-30`, `Services/PackageService.cs:245` | `yeni-isletme-dashboard.png` |
| 24 | ViewComponent | `CategoryMenu`, `TodaysDeals`, `ImpactCounter`, `ActiveReservation` (+ ekstra `FavoriteDeals`) | `ViewComponents/*.cs`; kullanım `Views/Home/Index.cshtml:31,40,71,79`, `Views/Shared/_Layout.cshtml:39` | `ana-sayfa-ogrenci.png` |

## Plan'daki ek kurallar

| Kural | Kanıt |
|---|---|
| Bütün POST'larda `[ValidateAntiForgeryToken]` | 30 `[HttpPost]` action'ın 30'unda var; AJAX'ta header adı `Program.cs:86`. Token'sız istek 400 döndü (test edildi). |
| Eşzamanlı rezervasyonda son paket tek kişiye | `Models/Entities/Package.cs:44` (`[Timestamp]`), `Services/ReservationService.cs:81`. Test: stoğu 1 olan pakete 4 kullanıcı aynı anda istek attı, sadece 1'i başarılı oldu. |
| Otomasyon (BackgroundService) | `BackgroundServices/PackageExpirationService.cs`, `Services/ReservationService.cs:361-386`. Test: teslim saati geçen paket kapandı, rezervasyon "Gelmedi" oldu, 3. kez gelmeyen kullanıcıya 7 gün yasak geldi; admin yasağı kaldırınca tekrar rezervasyon yapabildi. |
| Sahiplik kontrolü | `Areas/Isletme/Controllers/BusinessAreaController.cs:26`, `Services/PackageService.cs:167,179,245`. Test: işletme başka işletmenin paketini `/Isletme/Packages/Edit/4` ile açamadı (404). |
| Türkçe hata sayfaları | `Program.cs:109,113`, `Views/Home/StatusCode.cshtml` | 
