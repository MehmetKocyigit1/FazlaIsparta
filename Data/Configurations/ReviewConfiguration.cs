using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.Property(r => r.Comment).HasMaxLength(500);
            builder.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));

            // Rezervasyon başına tek yorum: 1-1 ilişki + benzersiz indeks.
            builder.HasOne(r => r.Reservation)
                   .WithOne(res => res.Review)
                   .HasForeignKey<Review>(r => r.ReservationId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(r => r.ReservationId).IsUnique();

            // Bu iki ilişki de Restrict: aksi halde SQL Server "multiple cascade paths" hatası verir.
            builder.HasOne(r => r.Business)
                   .WithMany(b => b.Reviews)
                   .HasForeignKey(r => r.BusinessId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.User)
                   .WithMany(u => u.Reviews)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
