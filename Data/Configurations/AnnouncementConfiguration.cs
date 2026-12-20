using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {
            builder.Property(a => a.Title).IsRequired().HasMaxLength(120);
            builder.Property(a => a.Content).IsRequired().HasMaxLength(500);
            builder.Property(a => a.ImagePath).HasMaxLength(250);
        }
    }
}
