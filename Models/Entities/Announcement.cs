namespace FazlaISPARTA.Models.Entities
{
    /// <summary>Admin'in ana sayfada gösterdiği duyuru / banner.</summary>
    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        /// <summary>Yayın başlangıç / bitiş tarihi (UTC). null ise sınır yok.</summary>
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
