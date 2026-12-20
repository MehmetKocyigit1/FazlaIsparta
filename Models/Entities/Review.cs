namespace FazlaISPARTA.Models.Entities
{
    /// <summary>Tamamlanan bir rezervasyon için işletmeye verilen puan ve yorum. Rezervasyon başına tek yorum.</summary>
    public class Review
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;

        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;

        /// <summary>1–5 arası puan.</summary>
        public int Rating { get; set; }
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
