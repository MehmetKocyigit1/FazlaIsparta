using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class FaqItemConfiguration : IEntityTypeConfiguration<FaqItem>
    {
        public void Configure(EntityTypeBuilder<FaqItem> builder)
        {
            builder.Property(f => f.Question).IsRequired().HasMaxLength(250);
            builder.Property(f => f.Answer).IsRequired().HasMaxLength(2000);
        }
    }
}
