using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Slug).IsRequired().HasMaxLength(60);
            builder.Property(c => c.IconClass).IsRequired().HasMaxLength(50);
            builder.HasIndex(c => c.Slug).IsUnique();
        }
    }
}
