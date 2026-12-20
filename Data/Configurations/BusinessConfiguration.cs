using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class BusinessConfiguration : IEntityTypeConfiguration<Business>
    {
        public void Configure(EntityTypeBuilder<Business> builder)
        {
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Description).HasMaxLength(1000);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(250);
            builder.Property(b => b.District).IsRequired().HasMaxLength(50);
            builder.Property(b => b.Phone).IsRequired().HasMaxLength(20);
            builder.Property(b => b.LogoPath).HasMaxLength(250);

            // 1-1 ilişki: Her kullanıcının en fazla bir işletmesi olur.
            // Kullanıcı silinmek istenirse işletme varken engellenir (Restrict) – döngüsel cascade oluşmaz.
            builder.HasOne(b => b.Owner)
                   .WithOne(u => u.Business)
                   .HasForeignKey<Business>(b => b.OwnerUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => b.OwnerUserId).IsUnique();
            builder.HasIndex(b => b.IsApproved);
        }
    }
}
