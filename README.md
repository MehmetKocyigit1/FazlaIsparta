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

1. `FazlaISPARTA.sln` dosyasını Visual Studio 2022 ile açın.
2. Bağlantı cümlesi `appsettings.json` içindedir (varsayılan: LocalDB, `FazlaIspartaDb`).
3. Veritabanı katmanı eklendikten sonra (Aşama 2) Package Manager Console'da `Update-Database` çalıştırın.
4. `F5` ile başlatın.

- Public site: `/`
- Yönetim paneli: `/Admin`
- İşletme paneli: `/Isletme`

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
docs/                        Proje planı
```

## Teslim notu

Teslim zip'ine `bin` ve `obj` klasörleri konmamalıdır (`.gitignore` bunları zaten dışarıda bırakır).
