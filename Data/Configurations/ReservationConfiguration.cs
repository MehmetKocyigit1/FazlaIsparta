using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.Property(r => r.PickupCode).IsRequired().HasMaxLength(6).IsFixedLength();
            builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(r => r.Price).HasPrecision(10, 2);

            // Rezervasyonu olan paket silinemez (Restrict).
            builder.HasOne(r => r.Package)
                   .WithMany(p => p.Reservations)
                   .HasForeignKey(r => r.PackageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.User)
                   .WithMany(u => u.Reservations)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Teslim kodu aynı paket içinde benzersiz.
            builder.HasIndex(r => new { r.PackageId, r.PickupCode }).IsUnique();
            builder.HasIndex(r => new { r.UserId, r.Status });
        }
    }
}
