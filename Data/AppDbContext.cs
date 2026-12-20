using FazlaISPARTA.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Data
{
    /// <summary>
    /// Uygulamanın veritabanı bağlamı. IdentityDbContext'ten türediği için Identity tabloları (AspNetUsers, AspNetRoles...)
    /// da bu bağlamda oluşur. Code First: tablolar bu sınıftaki DbSet'lerden ve Configurations klasöründeki
    /// Fluent API ayarlarından migration ile üretilir.
    /// </summary>
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Business> Businesses => Set<Business>();
        public DbSet<BusinessHour> BusinessHours => Set<BusinessHour>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Favorite> Favorites => Set<Favorite>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<FaqItem> FaqItems => Set<FaqItem>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tablolarının yapılandırması için base çağrısı şart.
            base.OnModelCreating(builder);

            // Data/Configurations altındaki tüm IEntityTypeConfiguration<T> sınıflarını uygula.
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
