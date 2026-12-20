using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            builder.Property(p => p.Title).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Description).HasMaxLength(1000);
            builder.Property(p => p.AllergenInfo).HasMaxLength(300);

            // Para alanları: toplam 10 basamak, virgülden sonra 2 basamak.
            builder.Property(p => p.OriginalPrice).HasPrecision(10, 2);
            builder.Property(p => p.DiscountedPrice).HasPrecision(10, 2);
            builder.Property(p => p.StudentPrice).HasPrecision(10, 2);
            builder.Property(p => p.StudentPerk).HasMaxLength(150);

            // Enum, veritabanında okunabilir olsun diye metin olarak tutulur ("Active", "SoldOut", "Closed").
            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

            // İşletmesi olan paket: işletme silinmek istenirse paketler varken engellenir.
            builder.HasOne(p => p.Business)
                   .WithMany(b => b.Packages)
                   .HasForeignKey(p => p.BusinessId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Kategorisi kullanılan paket varken kategori silinemez.
            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Packages)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Public listelemede en sık kullanılan filtreler için indeks.
            builder.HasIndex(p => new { p.Status, p.PickupEndUtc });
        }
    }
}
