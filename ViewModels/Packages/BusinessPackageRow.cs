namespace FazlaISPARTA.ViewModels.Packages
{
    /// <summary>İşletme panelindeki "Paketlerim" DataTables satırı.</summary>
    public class BusinessPackageRow
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string Stock { get; set; } = string.Empty;
        public string Pickup { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
