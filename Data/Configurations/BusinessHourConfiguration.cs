using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class BusinessHourConfiguration : IEntityTypeConfiguration<BusinessHour>
    {
        public void Configure(EntityTypeBuilder<BusinessHour> builder)
        {
            // İşletme silinirse saatleri de silinsin (saatlerin işletmesiz bir anlamı yok).
            builder.HasOne(h => h.Business)
                   .WithMany(b => b.Hours)
                   .HasForeignKey(h => h.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Bir işletmenin her gün için tek kaydı olur.
            builder.HasIndex(h => new { h.BusinessId, h.DayOfWeek }).IsUnique();
        }
    }
}
