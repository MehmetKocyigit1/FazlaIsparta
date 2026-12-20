namespace FazlaISPARTA.Models.Entities
{
    /// <summary>Sıkça sorulan soru. Admin panelinden yönetilir, SSS sayfasında listelenir.</summary>
    public class FaqItem
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
