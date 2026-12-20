using FazlaISPARTA.Models.Enums;

namespace FazlaISPARTA.ViewModels.Packages
{
    /// <summary>Paket kartında (liste, ana sayfa, işletme detayı) gösterilen bilgiler.</summary>
    public class PackageCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? BusinessLogoPath { get; set; }
        public string District { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = "bi-basket";
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        /// <summary>Doğrulanmış öğrenciye uygulanan fiyat (yoksa null).</summary>
        public decimal? StudentPrice { get; set; }
        public bool IsStudentOnly { get; set; }
        public string? StudentPerk { get; set; }
        /// <summary>Kartta öğrenci fırsatı rozeti gösterilsin mi?</summary>
        public bool HasStudentDeal => StudentPrice.HasValue || IsStudentOnly || !string.IsNullOrEmpty(StudentPerk);
        public int RemainingQuantity { get; set; }
        public DateTime PickupStartUtc { get; set; }
        public DateTime PickupEndUtc { get; set; }
        public string PickupText { get; set; } = string.Empty;
        public double? AverageRating { get; set; }
        public PackageStatus Status { get; set; }

        public int DiscountPercent => OriginalPrice <= 0 ? 0 : (int)Math.Round((1 - DiscountedPrice / OriginalPrice) * 100);
        public string BusinessInitial => string.IsNullOrEmpty(BusinessName) ? "?" : BusinessName.Substring(0, 1).ToUpperInvariant();
    }
}
