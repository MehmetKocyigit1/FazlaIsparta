namespace FazlaISPARTA.ViewModels.Packages
{
    public class PackageDetailsViewModel
    {
        public PackageCardViewModel Card { get; set; } = new();
        public string? Description { get; set; }
        public string? AllergenInfo { get; set; }
        public string BusinessAddress { get; set; } = string.Empty;
        public string BusinessPhone { get; set; } = string.Empty;
        public string OpenStatusText { get; set; } = string.Empty;
        public bool IsOpenNow { get; set; }
        public int ReviewCount { get; set; }

        /// <summary>Paket şu anda rezerve edilebilir mi? (aktif, stok var, teslim saati geçmemiş)</summary>
        public bool IsAvailable { get; set; }

        /// <summary>Giriş yapan kullanıcının bu pakette bekleyen rezervasyonu varsa teslim kodu.</summary>
        public string? MyPickupCode { get; set; }

        /// <summary>Giriş yapan kullanıcı öğrenci doğrulamasını yapmış mı?</summary>
        public bool IsStudentVerified { get; set; }

        /// <summary>Bu kullanıcının ödeyeceği fiyat (doğrulanmış öğrenciyse ve öğrenci fiyatı varsa o).</summary>
        public decimal PriceForMe => IsStudentVerified && Card.StudentPrice.HasValue ? Card.StudentPrice.Value : Card.DiscountedPrice;
    }
}
