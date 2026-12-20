using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.Models.Enums;

namespace FazlaISPARTA.Models.Entities
{
    /// <summary>İşletmenin açtığı "sürpriz paket" ilanı.</summary>
    public class Package
    {
        public int Id { get; set; }

        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AllergenInfo { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }

        /// <summary>Doğrulanmış öğrencilere uygulanan ek indirimli fiyat (isteğe bağlı, DiscountedPrice'tan küçük).</summary>
        public decimal? StudentPrice { get; set; }

        /// <summary>true ise paketi sadece öğrenci doğrulaması yapmış kullanıcılar rezerve edebilir.</summary>
        public bool IsStudentOnly { get; set; }

        /// <summary>Öğrencilere verilen ekstra (ör. "Yanında 1 çay ikram"). İsteğe bağlı.</summary>
        public string? StudentPerk { get; set; }

        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }

        /// <summary>Teslim aralığı başlangıcı (UTC).</summary>
        public DateTime PickupStartUtc { get; set; }

        /// <summary>Teslim aralığı bitişi (UTC).</summary>
        public DateTime PickupEndUtc { get; set; }

        public PackageStatus Status { get; set; } = PackageStatus.Active;

        /// <summary>İşletme "son kullanma tarihi geçmiş ürün içermez" onayını verdi mi?</summary>
        public bool ConfirmsNoExpiredItems { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Eşzamanlılık (concurrency) kontrolü. SQL Server her güncellemede bu değeri otomatik değiştirir.
        /// İki kullanıcı aynı anda son paketi almaya çalışırsa, ikinci kaydetme DbUpdateConcurrencyException fırlatır.
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
