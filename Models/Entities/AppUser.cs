using Microsoft.AspNetCore.Identity;

namespace FazlaISPARTA.Models.Entities
{
    /// <summary>
    /// Identity'nin IdentityUser sınıfından türeyen kullanıcı. E-posta, şifre özeti, roller vb. IdentityUser'dan gelir;
    /// projeye özel alanlar burada eklenir.
    /// </summary>
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        /// <summary>Teslim almaya gelmediği rezervasyon sayısı. 3 olunca 7 gün ban yer.</summary>
        public int NoShowCount { get; set; }

        /// <summary>Bu tarihe (UTC) kadar rezervasyon yapamaz. null ise ban yok.</summary>
        public DateTime? BannedUntil { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Öğrenci doğrulamasında girilen okul e-postası (.edu.tr). Bir okul e-postası tek hesapta kullanılabilir.</summary>
        public string? StudentEmail { get; set; }

        /// <summary>Okul e-postası kontrolünden geçti mi? Öğrenci fiyatları ve öğrenciye özel paketler buna bağlı.</summary>
        public bool IsStudentVerified { get; set; }

        public DateTime? StudentVerifiedAt { get; set; }

        public Business? Business { get; set; }
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
