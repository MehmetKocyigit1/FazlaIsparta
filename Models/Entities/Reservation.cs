using FazlaISPARTA.Models.Enums;

namespace FazlaISPARTA.Models.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        public int PackageId { get; set; }
        public Package Package { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;

        /// <summary>6 haneli teslim kodu. Aynı paket içinde benzersizdir.</summary>
        public string PickupCode { get; set; } = string.Empty;

        /// <summary>Rezervasyon anında belirlenen ve teslimde ödenecek tutar (öğrenci fiyatı uygulandıysa o).</summary>
        public decimal Price { get; set; }

        /// <summary>Öğrenci fiyatı uygulandı mı?</summary>
        public bool IsStudentPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        public Review? Review { get; set; }
    }
}
