# Fazla Isparta

Fırın, pastane, kafe ve restoranların gün sonunda kalan taze ürünlerini **sürpriz paket** olarak indirimli fiyatla öğrencilere sunduğu web platformu.

ISUBÜ Bilgisayar Mühendisliği · BLG-305 Web Teknolojileri ve Programlama · 2026–2027 Güz dönemi yıl sonu projesi.

**Ekip:** Mehmet Koçyiğit · Bilge Değirmenci · Kadir Sarıkaya

## Teknolojiler

- ASP.NET Core MVC (.NET 8), C#
- MS SQL Server + Entity Framework Core (Code First)
- ASP.NET Core Identity (rol tabanlı yetkilendirme)
- Bootstrap 5, AdminLTE 4 (Admin ve İşletme panelleri)
- jQuery, jQuery Validation (Unobtrusive), DataTables, SweetAlert2
- Kütüphaneler LibMan ile `wwwroot/lib` altında (`libman.json`)

## Çalıştırma

1. `FazlaISPARTA.sln` dosyasını Visual Studio 2022 (17.8+) ile açın. .NET 8 SDK gerekir.
2. Bağlantı cümlesi `appsettings.json` içindedir: bilgisayardaki SQL Server (`localhost`, Windows kimlik doğrulaması), veritabanı `FazlaIspartaDb`. Farklı bir sunucu adı kullanıyorsanız (ör. `.\SQLEXPRESS`) sadece `Server=` kısmını değiştirin.
3. `F5` ile başlatın. Uygulama ilk açılışta migration'ları **kendisi uygular** ve örnek verileri ekler (`Data/SeedData.cs`); `Update-Database` çalıştırmak gerekmez.

- Public site: `/`
- Yönetim paneli: `/Admin`
- İşletme paneli: `/Isletme`

### Test hesapları (seed)

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@fazlaisparta.com | Admin123! |
| İşletme (Gülbahçe Fırını) | firin@fazlaisparta.com | Isletme123! |
| İşletme (Lavanta Pastanesi) | pastane@fazlaisparta.com | Isletme123! |
| İşletme (Kampüs Kahve) | kafe@fazlaisparta.com | Isletme123! |
| Öğrenci | ogrenci@fazlaisparta.com | Ogrenci123! |

> Örnek öğrenci hesabı doğrulanmamış gelir; denemek için girişten sonra açılan sayfaya `.edu.tr` ile biten herhangi bir adres (ör. `2112012345@ogr.isparta.edu.tr`) yazabilirsiniz. Seed'de öğrenci fiyatlı, öğrenciye ekstralı ve sadece öğrencilere özel birer paket var.

> Örnek paketlerin teslim saatleri, veritabanının oluşturulduğu andan 2–5 saat sonrasına ayarlanır. Paketler süresi geçince otomatik kapanır; yeni örnek veri için veritabanını silip (`Drop-Database`) uygulamayı yeniden başlatabilirsiniz.

### Yayın

MonsterASP.NET adımları: [`docs/YAYIN.md`](docs/YAYIN.md). Yayından önce admin şifresini değiştirin.

### Rapor için

- İster-kanıt tablosu: [`docs/ISTER_KANITLARI.md`](docs/ISTER_KANITLARI.md)
- ER diyagramı (Mermaid): [`docs/ER_DIYAGRAMI.md`](docs/ER_DIYAGRAMI.md)
- Sunum için kısa açıklamalar: [`docs/ACIKLAMALAR.md`](docs/ACIKLAMALAR.md)
- Ekran görüntüleri: [`docs/EKRAN_GORUNTULERI.md`](docs/EKRAN_GORUNTULERI.md)

## Ekstra özellikler

- **Favorilerinden:** Favori işletmelerin aktif paketleri ana sayfada ayrı bölümde.
- **Kişisel etki ve rozetler:** Kurtarılan paket, tasarruf, tahmini kg ve 6 rozet (`/Impact`).
- **Açılış saatleri:** İşletme haftalık saatlerini girer; sitede "Şu an açık / kapalı" gösterilir.
- **Kullanıcı / İşletme girişi:** Giriş ve kayıt sayfalarında iki sekme; işletme hesabı kullanıcı sekmesinden (ya da tersi) giremez.
- **Öğrenci doğrulama:** Kullanıcı giriş yaptıktan sonra okul e-postasını (.edu.tr) girer; bir okul e-postası sadece bir hesapta kullanılabilir (`/Student`). Proje kapsamında e-posta gönderimi olmadığı için adrese kod gönderilmez, alan adı ve tekillik kontrol edilir.
- **Öğrenci fırsatları:** İşletme pakete öğrenci fiyatı, "sadece doğrulanmış öğrenciler" seçeneği ve "öğrencilere ekstra" (ör. yanında çay) ekleyebilir. Öğrenci fiyatı rezervasyonda otomatik uygulanır. Paket listesinde "Öğrenci fırsatları" filtresi var.

## Klasör yapısı

```
Areas/Admin, Areas/Isletme   Paneller (Controllers, Views)
Controllers/                 Public site controller'ları
Data/                        AppDbContext, Fluent API yapılandırmaları, seed
Models/Entities, Models/Enums
ViewModels/                  View'lara giden modeller
Services/                    İş mantığı (interface + DI)
BackgroundServices/          Zamanlanmış arka plan işleri
Helpers/                     Custom Html Helper'lar
TagHelpers/                  Custom Tag Helper'lar
ViewComponents/              ViewComponent'ler
Validation/                  Custom validation attribute'ları
docs/                        Plan, rapor belgeleri, ekran görüntüleri
```

## Teslim notu

Teslim zip'ine `bin` ve `obj` klasörleri konmamalıdır (`.gitignore` bunları zaten dışarıda bırakır).
