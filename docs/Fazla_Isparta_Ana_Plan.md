# Fazla Isparta — Proje Ana Planı (Yapay Zekâ Kodlama Asistanı İçin Prompt)

## 0. Rolün ve çalışma şeklin

Sen deneyimli bir ASP.NET Core MVC geliştiricisisin. 3 kişilik bir öğrenci grubuyla birlikte **Fazla Isparta** adlı projeyi geliştireceksin. Proje, ISUBÜ Bilgisayar Mühendisliği BLG-305 Web Teknolojileri ve Programlama dersinin yıl sonu projesi.

Çalışma kuralları:
- Projeyi **aşağıdaki aşamalara göre, sırayla** geliştir. Her aşamanın sonunda dur, yaptıklarını özetle ve onayımı bekle.
- Her aşamanın sonunda şunları ver:
  - Karşılanan **ister numaraları** (Bölüm 2)
  - Final raporunda ekran görüntüsü alınması gereken **dosya ve sayfa listesi**
- Grubun her üyesi finalde projenin her bölümüyle ilgili sorulara cevap vermek zorunda. Bu yüzden yazdığın önemli her yapıyı (Custom Tag Helper, ViewComponent, DI, concurrency vb.) 2–3 cümleyle **nasıl çalıştığını ve neden öyle yazdığını** açıkla.
- **Kapsam dışına çıkma.** Yapay zekâ, online ödeme, harita, e-posta veya push bildirimi ekleme. Bir şeyi plandan farklı yapman gerekirse önce bana sor.
- **Dil:** Kod (sınıf, metot, değişken adları) İngilizce, kullanıcının gördüğü her şey (arayüz metinleri, doğrulama mesajları, SweetAlert metinleri) Türkçe.

---

## 1. Proje özeti

Fazla Isparta; fırın, pastane, kafe ve restoranların gün sonunda kalan, tazeliğini koruyan ama ertesi güne bırakılamayacak ürünlerini **"sürpriz paket"** olarak indirimli fiyatla sattığı bir web platformu. Hedef kitle öncelikli olarak üniversite öğrencileri.

Temel akış:
1. İşletme bir paket ilanı açar: adet, normal fiyat, indirimli fiyat, kategori ve teslim saat aralığı.
2. Kullanıcı ilanları görür ve paketi rezerve eder. Stok bir azalır.
3. Sistem 6 haneli bir **teslim kodu** üretir.
4. Kullanıcı teslim saatinde işletmeye gider ve kodu söyler. İşletme kodu panelinden doğrular.
5. Ödeme teslimde işletmede yapılır. **Sistemde online ödeme yok.**
6. Kullanıcı işletmeyi puanlar.

Sistem üç bölümden oluşur:
- **Public site:** Herkes ilanları görebilir. Rezervasyon için giriş gerekir.
- **Isletme Area:** İşletmenin paneli.
- **Admin Area:** Yönetim paneli. Admin'de yapılan değişiklikler public sitede görünür (ister #6).

---

## 2. Zorunlu isterler (puanlama bunlara göre yapılır, HEPSİ karşılanmalı)

| # | İster | Projede karşılanacağı yer |
|---|---|---|
| 1 | Proje raporu | Her aşamada kanıt listesi ver |
| 2 | .NET 8/9/10/11 | **.NET 10** |
| 3 | MS SQL + EF Core **Code First** | Entity'ler → Migration → SQL Server. Başlangıç verisi seed ile |
| 4 | Uygulama çalışmalı | Her aşama sonunda derlenip çalışmalı |
| 5 | Site yayında | MonsterASP.NET (Aşama 7) |
| 6 | Admin değişikliği public'e yansımalı | İşletme onayı → public'te görünür. Kategori → filtre menüsü. Duyuru/banner → ana sayfa. SSS → SSS sayfası |
| 7 | MVC kalıbı | İnce controller, iş mantığı Service katmanında, View'lar ViewModel alır, View'da DbContext yok |
| 8 | İstenen özellikler | Bu dokümandaki kapsamın tamamı |
| 9 | Html Helper | Admin formlarında `Html.DropDownListFor`, `Html.DisplayNameFor` vb. |
| 10 | **Custom Html Helper** | `Html.PriceTag(...)` ve `Html.StatusBadge(...)` (Bölüm 6) |
| 11 | Tag Helper | `asp-for`, `asp-action`, `asp-area`, `asp-validation-for` vb. |
| 12 | **Custom Tag Helper** | `<countdown>` ve `<stock-badge>` (Bölüm 6) |
| 13 | Server side validation | DataAnnotations + `ModelState.IsValid` + custom validation attribute'ları |
| 14 | Client side validation | jQuery Validation Unobtrusive + custom attribute'lar için client adapter |
| 15 | Dependency Injection | Service interface'leri, DbContext ve BackgroundService `Program.cs`'te kayıtlı |
| 16 | **Server side paging** | Public ilan listesi `Skip/Take` ile sayfalanır (`?page=2`) |
| 17 | jQuery | AJAX ile rezervasyon, favori, teslim kodu doğrulama |
| 18 | jQuery DataTables | Admin ve İşletme tabloları, **`serverSide: true`** ile |
| 19 | SweetAlert | SweetAlert2 ile tüm onay ve sonuç mesajları |
| 20 | Admin teması | AdminLTE (Admin ve Isletme area'ları için ayrı layout) |
| 21 | Area | `Areas/Admin` ve `Areas/Isletme` |
| 22 | Authentication | ASP.NET Core Identity (cookie) |
| 23 | Authorization | Rol tabanlı + `ApprovedBusiness` policy'si |
| 24 | **ViewComponent** | `CategoryMenu`, `TodaysDeals`, `ImpactCounter`, `ActiveReservation` |

---

## 3. Teknoloji ve yapı

- ASP.NET Core MVC, **.NET 10**, C#
- Entity Framework Core + SQL Server (yerelde LocalDB veya SQL Server Express)
- ASP.NET Core Identity. `AppUser : IdentityUser`, roller: `Admin`, `Business`, `User`
- Bootstrap 5 (public site), AdminLTE (Admin ve Isletme area'ları)
- jQuery, jQuery Validation + Unobtrusive, DataTables, SweetAlert2. Kütüphaneler LibMan ile `wwwroot/lib` altına.
- Arka plan görevi: `BackgroundService` (Hangfire yok)
- Tek proje, düzenli klasör yapısı:

```
FazlaIsparta.Web/
  Areas/
    Admin/      (Controllers, Views)
    Isletme/    (Controllers, Views)
  Controllers/
  Data/
    AppDbContext.cs
    Configurations/   (Fluent API)
    SeedData.cs
  Models/
    Entities/
    Enums/
  ViewModels/
  Services/
    Interfaces/
  BackgroundServices/
  Helpers/          (Custom Html Helper)
  TagHelpers/       (Custom Tag Helper)
  ViewComponents/
  Validation/       (custom validation attribute'ları)
  wwwroot/
    js/
    css/
    lib/
```

---

## 4. Veri modeli (Code First)

**AppUser** (IdentityUser'dan türer)
- FullName
- NoShowCount (int)
- BannedUntil (DateTime?)
- CreatedAt

**Business**
- Id, OwnerUserId (FK → AppUser, 1-1)
- Name, Description, Address, District, Phone, LogoPath
- IsApproved (bool), CreatedAt

**Category**
- Id, Name, Slug, IconClass, IsActive, DisplayOrder

**Package**
- Id, BusinessId (FK), CategoryId (FK)
- Title, Description, AllergenInfo
- OriginalPrice, DiscountedPrice (decimal(10,2))
- TotalQuantity, RemainingQuantity
- PickupStartUtc, PickupEndUtc
- Status (enum: Active, SoldOut, Closed)
- ConfirmsNoExpiredItems (bool, zorunlu true)
- CreatedAt
- **RowVersion** (`[Timestamp]`, concurrency için)

**Reservation**
- Id, PackageId (FK), UserId (FK)
- PickupCode (6 haneli, paket içinde benzersiz)
- Status (enum: Pending, Completed, Cancelled, NoShow)
- CreatedAt, CompletedAt

**Review**
- Id, ReservationId (FK, unique: rezervasyon başına tek yorum)
- BusinessId, UserId
- Rating (1–5), Comment, CreatedAt

**Favorite**
- UserId + BusinessId (composite key)

**Announcement**
- Id, Title, Content, ImagePath, IsActive, DisplayOrder, StartDate, EndDate

**FaqItem**
- Id, Question, Answer, DisplayOrder, IsActive

İlişkiler Fluent API ile `Configurations/` altında tanımlansın. Silme davranışları bilinçli seçilsin: döngüsel cascade olmasın, rezervasyonu olan paket silinmesin.

**Seed verisi:**
- Roller
- Admin kullanıcısı (bilgiler appsettings'ten)
- 6 kategori: Fırın, Pastane, Kafe, Restoran, Tatlı, Diğer
- 3 onaylı örnek işletme + bunlara ait örnek paketler
- 2 duyuru, 5 SSS

---

## 5. İş kuralları

**Zaman**
- Veritabanında her zaman UTC tutulur.
- Ekranda Türkiye saatine (`Europe/Istanbul`) çevrilir. Bunun için tek bir yardımcı servis kullanılsın.

**İşletme kaydı**
- Kayıt formunda "Kullanıcı" veya "İşletme" seçilir.
- İşletme kaydında `Business` kaydı `IsApproved = false` olarak oluşur.
- Onaylanmamış işletme panele girebilir ama ilan açamaz (`ApprovedBusiness` policy'si).
- Public sitede sadece onaylı işletmeler ve onların ilanları görünür.

**İlan oluşturma doğrulamaları**
- `DiscountedPrice < OriginalPrice` → custom attribute `[LessThan(nameof(OriginalPrice))]`
- `PickupEndUtc > PickupStartUtc` → custom attribute `[DateGreaterThan(nameof(PickupStart))]`
- Teslim başlangıcı geçmişte olamaz.
- Adet 1–50 arası.
- "STT'si geçmiş ürün içermez" onay kutusu işaretlenmek zorunda.
- Bu custom attribute'lar hem sunucuda hem istemcide çalışsın: `IClientModelValidator` + `$.validator.addMethod`.

**Rezervasyon (AJAX, POST, AntiForgery token ile)**
Kontroller:
- Kullanıcı `User` rolünde olmalı.
- `BannedUntil` geçmiş olmalı.
- Paket `Active` olmalı, `RemainingQuantity > 0` olmalı, `now < PickupEndUtc` olmalı.
- Aynı kullanıcının aynı pakete aktif (`Pending`) bir rezervasyonu olmamalı.

İşlem:
- `RemainingQuantity` azaltılır, stok sıfıra inerse Status `SoldOut` olur.
- Eşzamanlılık `RowVersion` ile korunur. `DbUpdateConcurrencyException` yakalanınca kullanıcıya "Paket az önce tükendi" mesajı gösterilir.
- JSON döner: `{ success, message, pickupCode, remaining }`

**İptal**
- Teslim başlangıcından 1 saat öncesine kadar yapılabilir.
- Stok geri eklenir.

**Teslim**
- İşletme panelinde kod girilir (AJAX).
- Sadece kendi paketlerine ait `Pending` rezervasyonlar bulunur.
- Bulunan rezervasyon `Completed` olur.

**BackgroundService (5 dakikada bir çalışır)**
- Teslim bitiş saati geçen `Active` ve `SoldOut` paketleri `Closed` yapar.
- Süresi geçen `Pending` rezervasyonları `NoShow` yapar ve kullanıcının `NoShowCount` değerini artırır.
- `NoShowCount` 3'e ulaşınca `BannedUntil = now + 7 gün` olur ve sayaç sıfırlanır.
- DbContext, `IServiceScopeFactory` ile scope açılarak kullanılır. Bunun nedenini açıkla.

**Puanlama**
- Sadece `Completed` rezervasyon için yapılabilir.
- Rezervasyon başına bir kez.

**Etki sayacı**
- Tamamlanan paket sayısı
- Toplam tasarruf: `Σ (OriginalPrice − DiscountedPrice)`
- Tahmini kurtarılan gıda: paket × 0,8 kg (sabit, "tahmini" olarak etiketlenir)

---

## 6. Özel bileşenler

**Custom Html Helper** (`Helpers/HtmlHelperExtensions.cs`)
- `@Html.PriceTag(original, discounted)` → üstü çizili eski fiyat, yeni fiyat ve "%60 indirim" rozeti (`IHtmlContent` döner)
- `@Html.StatusBadge(ReservationStatus status)` → duruma göre renkli Bootstrap rozeti

**Custom Tag Helper** (`TagHelpers/`)
- `<countdown end-utc="@Model.PickupEndUtc"></countdown>` → `data-end` attribute'lu bir span üretir. `wwwroot/js/countdown.js` her saniye "02:14:05 kaldı" şeklinde günceller.
- `<stock-badge remaining="@Model.RemainingQuantity"></stock-badge>` → 0 ise "Tükendi", 3 veya daha azsa "Son X paket!", diğer durumlarda "X paket"

**ViewComponent'ler** (`ViewComponents/`)
- `CategoryMenu` → aktif kategoriler (admin'den yönetilir, ister #6 ile bağlantılı)
- `TodaysDeals` → ana sayfada bugünün aktif paketleri
- `ImpactCounter` → etki sayacı
- `ActiveReservation` → navbar'da kullanıcının aktif rezervasyon sayısı ve en yakın teslim saati

---

## 7. Sayfalar

**Public site**
- **Ana sayfa:** Admin'den gelen banner/duyurular, `TodaysDeals`, `ImpactCounter`, kategori kısayolları
- **Paketler (`/Packages`):**
  - Filtreler: kategori, ilçe, maksimum fiyat
  - Sıralama: en yeni, en ucuz, en çok indirim
  - **Server side paging**, sayfa başına 9 paket
- **Paket detay:** `PriceTag`, `countdown`, `stock-badge`, alerjen bilgisi, "Rezerve Et" butonu (SweetAlert onayı → AJAX)
- **İşletme detay:** İşletme bilgileri, aktif paketleri, puan ortalaması, yorumlar, favori butonu (AJAX)
- **Hesap:** Kayıt (Kullanıcı/İşletme seçimi), giriş, çıkış
- **Rezervasyonlarım:** Aktif ve geçmiş rezervasyonlar, `StatusBadge`, teslim kodu, iptal (SweetAlert), puan verme
- **Favorilerim**
- **SSS** ve **Hakkımızda**

**Isletme Area** (`[Authorize(Roles="Business")]`, AdminLTE)
- **Dashboard:** Bugünkü paketler, bekleyen teslimler, toplam kurtarılan paket, ortalama puan
- **Paketlerim:** CRUD. Oluşturma ve düzenleme `ApprovedBusiness` policy'si gerektirir.
- **Rezervasyonlar:** DataTables `serverSide: true`
- **Teslim kodu doğrulama:** Tek input + AJAX + SweetAlert sonucu
- **İşletme profili:** Düzenleme

**Admin Area** (`[Authorize(Roles="Admin")]`, AdminLTE)
- **Dashboard:** Toplam kullanıcı, işletme, paket, rezervasyon ve bekleyen onaylar
- **İşletmeler:** DataTables + onayla/reddet (SweetAlert)
- **Kategoriler, Duyurular, SSS:** CRUD
- **Kullanıcılar:** Liste, ban kaldırma
- **Tüm rezervasyonlar:** DataTables `serverSide: true`

**DataTables server-side endpoint'leri**
- POST ile çalışsın.
- DataTables parametrelerini (draw, start, length, search, order) okuyan ortak bir model kullansın.
- Dönüş: `{ draw, recordsTotal, recordsFiltered, data }`

---

## 8. Aşamalar (her aşama sonunda dur ve onay bekle)

1. **Kurulum:**
   - Proje iskeleti ve klasör yapısı
   - LibMan ile kütüphaneler
   - Public ve Admin layout'ları
   - Connection string, git `.gitignore` (bin/obj hariç tutulsun)
2. **Veri katmanı:**
   - Entity'ler, enum'lar, Fluent API
   - İlk migration ve seed verisi
   - ER diyagramını metin olarak ver (Mermaid erDiagram), rapora konulacak
3. **Kimlik ve yapı:**
   - Identity, roller, kayıt/giriş
   - Admin ve Isletme area'ları, AdminLTE layout
   - `ApprovedBusiness` policy'si
4. **Admin modülü:**
   - İşletme onayı, kategori/duyuru/SSS CRUD
   - DataTables, SweetAlert
   - Html Helper kullanımı
5. **İşletme modülü:**
   - Paket CRUD ve custom validation attribute'ları (server + client)
   - Rezervasyon tablosu, teslim kodu doğrulama
6. **Public site ve rezervasyon:**
   - Listeleme, filtre, server side paging
   - Detay sayfaları, AJAX rezervasyon ve concurrency
   - İptal, favoriler, puanlama
   - Custom Html Helper ve Custom Tag Helper'lar
7. **Otomasyon, bileşenler ve yayın:**
   - BackgroundService
   - 4 ViewComponent
   - Etki sayacı
   - MonsterASP.NET'e yayın: production connection string ortam değişkeni veya `appsettings.Production.json` ile, migration'lar uygulama açılışında `Database.Migrate()` ile uygulanır
8. **Kontrol:**
   - 24 isterin her biri için hangi dosya ve satırda karşılandığını gösteren bir **ister-kanıt tablosu** çıkar
   - Eksik kalan ister varsa listele

---

## 9. Kod kalitesi

- Controller'larda iş mantığı olmasın, servislere taşınsın. Servisler interface üzerinden DI ile alınsın.
- Async/await kullanılsın.
- Bütün POST'larda `[ValidateAntiForgeryToken]` olsun. AJAX isteklerinde token header ile gönderilsin.
- Bir işletme başka bir işletmenin paketini veya rezervasyonunu URL'deki ID'yi değiştirerek göremesin ya da düzenleyemesin. Her sorguda sahiplik kontrolü yapılsın.
- Hata durumlarında kullanıcıya Türkçe ve anlaşılır mesaj gösterilsin. Hassas hata detayı gösterilmesin.
- Kodda gereksiz karmaşıklık olmasın. Bu bir ders projesi ve grubun her üyesi kodu anlatabilmeli.

**Başla:** Aşama 1'i uygula ve sonunda dur.
