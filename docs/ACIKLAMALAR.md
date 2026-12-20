# Sunumda sorulabilecek yapıların kısa açıklamaları

Her başlık 2–3 cümlelik, ezberlemeden anlatılabilecek bir özet ve kodda bakılacak yer.

## Dependency Injection (DI)
Sınıflar ihtiyaç duydukları servisleri kendileri `new` ile oluşturmaz; constructor'da interface olarak ister, ASP.NET Core bunları `Program.cs`'teki kayıtlara göre verir. Böylece controller sadece `IPackageService`'i bilir, veritabanı detaylarını bilmez ve servis kolayca değiştirilebilir/test edilebilir. Ömürler: `Scoped` (her istek için bir tane, DbContext ve servislerimiz), `Singleton` (uygulama boyunca bir tane, `TimeService`). → `Program.cs:66-83`

## MVC ve servis katmanı
Controller sadece isteği alır, servise iletir ve sonucu View'a verir; iş kuralları (stok düşürme, iptal süresi, ban) servislerdedir. View'lar entity değil ViewModel alır, böylece view'a sadece göstereceği alanlar gider ve view içinde veritabanı sorgusu yapılmaz. → `Controllers/PackagesController.cs`, `Services/PackageService.cs`

## Custom Html Helper
`IHtmlHelper` için yazılmış bir extension metottur; view'da `@Html.PriceTag(150, 60)` yazınca üstü çizili eski fiyat, yeni fiyat ve indirim yüzdesini içeren HTML üretir. Aynı HTML'i her sayfada tekrar yazmak yerine tek yerde tutarız. → `Helpers/HtmlHelperExtensions.cs`

## Custom Tag Helper
HTML etiketi gibi görünen ama sunucuda C# ile işlenen bileşendir. `<countdown end-utc="...">` etiketi sunucuda bir `<span>`'e dönüşür, kalan süreyi yazar ve `countdown.js` bu süreyi saniye saniye azaltır. `<stock-badge remaining="2">` stok azsa "Son 2 paket!" rozetini üretir. → `TagHelpers/`

## ViewComponent
Kendi verisini kendisi çeken küçük, tekrar kullanılabilir sayfa parçasıdır (partial view + mini controller gibi). Örneğin `ActiveReservation` her sayfada navbar'da aktif rezervasyon sayısını gösterir; bunun için her controller'a kod eklemek gerekmez. → `ViewComponents/`, kullanım `@await Component.InvokeAsync("CategoryMenu")`

## Server side validation ve custom attribute
Kurallar ViewModel'de attribute olarak yazılır (`[Required]`, `[Range]`, `[LessThan(nameof(OriginalPrice))]`). Form post edilince controller `ModelState.IsValid`'e bakar; geçersizse form hatalarla geri döner. Custom attribute'lar `ValidationAttribute`'tan türetilip `IsValid` metodu yazılarak yapılır. → `Validation/`

## Client side validation
Aynı attribute'lar `IClientModelValidator` ile HTML'e `data-val-*` özellikleri yazar; jQuery Validation Unobtrusive bunları okuyup formu gönderilmeden tarayıcıda kontrol eder. Kendi kurallarımız için `validation.js`'te küçük adaptörler var. Tarayıcı kontrolü atlanabileceği için sunucu kontrolü her zaman yine yapılır. → `wwwroot/js/validation.js`

## Server side paging
Bütün paketleri çekip tarayıcıda bölmek yerine SQL'e `OFFSET/FETCH` gönderilir (`Skip((page-1)*9).Take(9)`), yani veritabanından sadece o sayfanın 9 kaydı gelir. → `Services/PackageService.cs:92`

## DataTables serverSide
Tablo her sayfa/arama/sıralama değişiminde sunucuya JSON POST eder (`start`, `length`, `search`, `order`); sunucu sadece o sayfanın satırlarını ve toplam sayıları döner. Binlerce kayıt olsa da sayfa hızlı kalır. → `wwwroot/js/panel.js` (`fiDataTable`), `ViewModels/Shared/DataTables*.cs`

## Area
Büyük uygulamayı bölümlere ayırır: `Areas/Admin` ve `Areas/Isletme` kendi controller, view ve layout'larına sahiptir. URL'ler `/Admin/...` ve `/Isletme/...` olur. → `Program.cs:124` (area route)

## Authentication ve Authorization
Kimlik doğrulama ASP.NET Core Identity ile cookie tabanlıdır (şifreler hash'lenir, 5 hatalı denemede 5 dk kilit). Yetkilendirme rollerle (`[Authorize(Roles = "Admin")]`) ve bir policy ile yapılır: `ApprovedBusiness` policy'si, işletmenin admin tarafından onaylanıp onaylanmadığını veritabanından kontrol eder; onaysız işletme paket açamaz. → `Infrastructure/ApprovedBusinessRequirement.cs`

## Eşzamanlılık (concurrency) – son paket
`Package` tablosunda `[Timestamp] RowVersion` sütunu var; SQL Server bu değeri her güncellemede değiştirir. İki öğrenci aynı anda son paketi alırsa ikinci kaydetmede EF Core satırın değiştiğini fark edip `DbUpdateConcurrencyException` fırlatır; o kullanıcıya "Paket az önce tükendi" denir. Test: 4 eşzamanlı istekten sadece 1'i başarılı oldu. → `Services/ReservationService.cs:81`

## BackgroundService ve IServiceScopeFactory
`PackageExpirationService` uygulama açıkken 5 dakikada bir çalışır: süresi geçen paketleri kapatır, gelinmeyen rezervasyonları "Gelmedi" yapar, 3 kez gelmeyen kullanıcıya 7 gün yasak koyar. BackgroundService Singleton olduğu için Scoped olan DbContext'i doğrudan alamaz; her turda `IServiceScopeFactory` ile yeni bir scope açıp servisi oradan alır, iş bitince scope kapanır. → `BackgroundServices/PackageExpirationService.cs`

## AntiForgery (CSRF) koruması
Bütün POST'larda `[ValidateAntiForgeryToken]` var. Formlar token'ı gizli alan olarak, AJAX istekleri `RequestVerificationToken` header'ı ile gönderir; token'sız istek 400 hatası alır. → `wwwroot/js/site.js:8`

## Saatler (UTC)
Veritabanında saatler UTC tutulur, ekranda Türkiye saatine çevrilir (`TimeService`). Sunucu hangi ülkede olursa olsun geri sayım ve "şu an açık" bilgisi doğru çalışır.
