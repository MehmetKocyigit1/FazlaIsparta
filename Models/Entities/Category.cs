namespace FazlaISPARTA.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        /// <summary>URL'de kullanılan kısa ad. Örn: "pastane" → /Packages?category=pastane</summary>
        public string Slug { get; set; } = string.Empty;

        /// <summary>Bootstrap Icons sınıfı. Örn: "bi-cup-hot"</summary>
        public string IconClass { get; set; } = "bi-basket";

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        public ICollection<Package> Packages { get; set; } = new List<Package>();
    }
}
