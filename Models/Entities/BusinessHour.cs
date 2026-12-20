namespace FazlaISPARTA.Models.Entities
{
    /// <summary>
    /// İşletmenin haftalık açılış/kapanış saatleri (ekstra özellik). Her işletmenin haftanın her günü için bir kaydı vardır.
    /// Saatler Türkiye saatiyle tutulur (gün içi saat olduğu için UTC'ye çevrilmez).
    /// </summary>
    public class BusinessHour
    {
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }

        /// <summary>O gün tamamen kapalı mı?</summary>
        public bool IsClosed { get; set; }
    }
}
