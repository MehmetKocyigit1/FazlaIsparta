namespace FazlaISPARTA.Models.Entities
{
    /// <summary>Kullanıcının favori işletmesi. Birincil anahtar (UserId, BusinessId) ikilisidir (composite key).</summary>
    public class Favorite
    {
        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;

        public int BusinessId { get; set; }
        public Business Business { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
