using FazlaISPARTA.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazlaISPARTA.Data.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(100);

            // Okul e-postası: aynı adres iki hesapta öğrenci doğrulaması için kullanılamasın (boş olanlar hariç).
            builder.Property(u => u.StudentEmail).HasMaxLength(256);
            builder.HasIndex(u => u.StudentEmail).IsUnique().HasFilter("[StudentEmail] IS NOT NULL");
        }
    }
}
