# Yayına alma (MonsterASP.NET) – İster 5

Uygulama açılışta `Data/SeedData.cs` içindeki `db.Database.MigrateAsync()` ile **migration'ları kendisi uygular** ve rolleri, admin hesabını, kategorileri, örnek verileri ekler. Bu yüzden sunucuda elle `Update-Database` çalıştırmak gerekmez; sadece doğru bağlantı cümlesi verilmelidir.

Kaynak: [MonsterASP.NET – ASP.NET Core with an MSSQL database](https://help.monsterasp.net/books/deploy/page/how-to-deploy-net-core-web-application-with-mssql-using-visual-studio)

## 1. MonsterASP.NET tarafı

1. monsterasp.net'te ücretsiz hesap açın, Control Panel'den **yeni website** oluşturun (.NET 8 seçili olsun).
2. Control Panel'den **MSSQL veritabanı** oluşturun. Veritabanı sayfasındaki **local** (iç ağ) bağlantı cümlesini kopyalayın. Site ile veritabanı aynı ağda olduğu için uygulamada local olanı kullanın.
3. Website → **Deploy** → "Visual Studio access" kartında **WebDeploy = Enabled** yapın.
4. Aynı sayfadan **Download publish profile** ile `.publishSettings` dosyasını indirin.

## 2. Bağlantı cümlesi (şifre GitHub'a gitmez)

İki yoldan biri:

- **A) Dosya ile:** `appsettings.Production.example.json` dosyasını kopyalayıp adını `appsettings.Production.json` yapın, `DefaultConnection` ve `AdminUser:Password` değerlerini doldurun. Bu dosya `.gitignore`'da olduğu için GitHub'a gönderilmez ama Visual Studio publish ederken sunucuya yüklenir.
- **B) Ortam değişkeni ile:** Panelde ortam değişkeni tanımlanabiliyorsa `ConnectionStrings__DefaultConnection` ve `AdminUser__Password` değişkenlerini girin (çift alt çizgi = iç içe ayar).

> Not: Admin hesabı sadece **ilk açılışta** oluşturulur. Sonradan şifreyi değiştirmek için siteye admin olarak girip değiştirin ya da veritabanını sıfırlayın. Yayından önce `appsettings.json` içindeki örnek şifre (`Admin123!`) kullanılmamalı.

## 3. Visual Studio'dan yayın

1. Solution Explorer → projeye sağ tık → **Publish** → **Import profile** → indirdiğiniz `.publishSettings`.
2. **Show all settings** → Configuration: `Release`, Target framework: `net8.0`, Deployment mode: `Framework-dependent`.
3. (İsteğe bağlı) Database ve Entity Framework Migrations bölümüne de aynı bağlantı cümlesini girebilirsiniz; girmeseniz de uygulama açılışta migration'ı kendisi uygular.
4. **Publish**. Bittiğinde site adresi açılır.

## 4. Yayın sonrası kontrol listesi

- [ ] Ana sayfa açılıyor, paketler ve kategoriler görünüyor (seed verisi oluştu).
- [ ] `/Admin` admin hesabıyla açılıyor; bir kategori ekleyince ana sayfadaki kategori menüsünde görünüyor (İster 6).
- [ ] Yeni işletme kaydı → admin onayı → işletme public "İşletmeler" sayfasında görünüyor (İster 6).
- [ ] Logo/duyuru görseli yüklenebiliyor (`wwwroot/uploads` klasörüne yazma izni).
- [ ] Bilinmeyen bir adres Türkçe 404 sayfası gösteriyor; hata detayı görünmüyor (Production'da `UseExceptionHandler`).
- [ ] Rapor için canlı site adresi ve ekran görüntüleri alındı.

## Sorun giderme

| Belirti | Olası neden |
|---|---|
| HTTP 500.30 açılışta | Bağlantı cümlesi yanlış ya da veritabanı oluşturulmamış. Panelde log'a bakın. |
| Sayfalar açılıyor, giriş yapılamıyor | Tarayıcı çerezleri; HTTPS ile açın. |
| Görsel yüklenmiyor | `wwwroot/uploads` klasörüne yazma izni yok. |
| Saatler 3 saat kayık | Sunucu saat dilimi bulunamadı; `TimeService` Türkiye saatine (+3) sabit yedekle çevirir, kontrol edin. |
