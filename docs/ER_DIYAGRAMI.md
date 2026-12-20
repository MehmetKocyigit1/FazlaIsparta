# Veritabanı ER diyagramı

EF Core Code First ile oluşturulur (`Data/AppDbContext.cs`, `Data/Configurations/*.cs`, migration'lar: `Data/Migrations/20261220211602_InitialCreate.cs`, `Data/Migrations/20261220223854_StudentFeatures.cs`). Identity tabloları (AspNetRoles, AspNetUserRoles vb.) sadeleştirmek için gösterilmedi; `AspNetUsers` tablosu `AppUser` olarak yer alıyor.

GitHub ve VS Code bu diyagramı doğrudan çizer. Rapor için görsel gerekirse kodu https://mermaid.live adresine yapıştırıp PNG indirebilirsiniz.

```mermaid
erDiagram
    AppUser ||--o| Business : "sahibidir (1-1)"
    AppUser ||--o{ Reservation : yapar
    AppUser ||--o{ Favorite : ekler
    AppUser ||--o{ Review : yazar
    Business ||--o{ Package : "ilan açar"
    Business ||--o{ BusinessHour : "açılış saatleri"
    Business ||--o{ Favorite : "favorilenir"
    Business ||--o{ Review : "puanlanır"
    Category ||--o{ Package : "kategorisi"
    Package ||--o{ Reservation : "rezerve edilir"
    Reservation ||--o| Review : "puanlanır (1-1)"

    AppUser {
        string Id PK
        string Email
        string FullName
        int NoShowCount
        datetime BannedUntil "null olabilir"
        string StudentEmail "okul e-postası, unique"
        bool IsStudentVerified
        datetime StudentVerifiedAt
        datetime CreatedAt
    }
    Business {
        int Id PK
        string OwnerUserId FK "unique"
        string Name
        string Description
        string Address
        string District
        string Phone
        string LogoPath
        bool IsApproved
        datetime CreatedAt
    }
    BusinessHour {
        int Id PK
        int BusinessId FK
        int DayOfWeek "BusinessId+DayOfWeek unique"
        time OpenTime
        time CloseTime
        bool IsClosed
    }
    Category {
        int Id PK
        string Name
        string Slug "unique"
        string IconClass
        bool IsActive
        int DisplayOrder
    }
    Package {
        int Id PK
        int BusinessId FK
        int CategoryId FK
        string Title
        string Description
        string AllergenInfo
        decimal OriginalPrice "decimal(10,2)"
        decimal DiscountedPrice "decimal(10,2)"
        decimal StudentPrice "öğrenci fiyatı, null olabilir"
        bool IsStudentOnly
        string StudentPerk "öğrencilere ekstra"
        int TotalQuantity
        int RemainingQuantity
        datetime PickupStartUtc
        datetime PickupEndUtc
        string Status "Active, SoldOut, Closed"
        bool ConfirmsNoExpiredItems
        rowversion RowVersion "eşzamanlılık"
    }
    Reservation {
        int Id PK
        int PackageId FK
        string UserId FK
        string PickupCode "6 hane; PackageId+PickupCode unique"
        decimal Price "ödenecek tutar"
        bool IsStudentPrice
        string Status "Pending, Completed, Cancelled, NoShow"
        datetime CreatedAt
        datetime CompletedAt
    }
    Review {
        int Id PK
        int ReservationId FK "unique"
        int BusinessId FK
        string UserId FK
        int Rating "CHECK 1-5"
        string Comment
        datetime CreatedAt
    }
    Favorite {
        string UserId PK,FK
        int BusinessId PK,FK
        datetime CreatedAt
    }
    Announcement {
        int Id PK
        string Title
        string Content
        string ImagePath
        bool IsActive
        int DisplayOrder
        datetime StartDate
        datetime EndDate
    }
    FaqItem {
        int Id PK
        string Question
        string Answer
        int DisplayOrder
        bool IsActive
    }
```

## Silme davranışları

- İşletme, paket, rezervasyon ve yorum ilişkileri **Restrict**: geçmiş kayıtlar yanlışlıkla toplu silinmesin diye. Rezervasyonu olan paket silinemez, sadece satışa kapatılır.
- `BusinessHour` ve `Favorite` **Cascade**: işletme silinirse saatleri ve favori kayıtları da silinir.
