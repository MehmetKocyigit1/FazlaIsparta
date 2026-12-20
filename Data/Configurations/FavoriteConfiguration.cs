using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            // Composite key: aynı kullanıcı aynı işletmeyi iki kez favorileyemez.
            builder.HasKey(f => new { f.UserId, f.BusinessId });

            // Favori, kullanıcıya ve işletmeye bağlı küçük bir kayıttır; ikisinden biri silinirse favori de silinir.
            builder.HasOne(f => f.User)
                   .WithMany(u => u.Favorites)
                   .HasForeignKey(f => f.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(f => f.Business)
                   .WithMany(b => b.Favorites)
                   .HasForeignKey(f => f.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
