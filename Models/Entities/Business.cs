namespace FazlaISPARTA.Models.Entities
{
    public class Business
    {
        public int Id { get; set; }

        /// <summary>İşletme sahibinin kullanıcı Id'si (AppUser ile 1-1).</summary>
        public string OwnerUserId { get; set; } = string.Empty;
        public AppUser Owner { get; set; } = null!;

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Address { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? LogoPath { get; set; }

        /// <summary>Admin onaylayana kadar false. Onaysız işletme ilan açamaz ve public sitede görünmez.</summary>
        public bool IsApproved { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Package> Packages { get; set; } = new List<Package>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<BusinessHour> Hours { get; set; } = new List<BusinessHour>();
    }
}
