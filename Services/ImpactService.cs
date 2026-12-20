using FazlaISPARTA.Data;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Home;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    /// <summary>
    /// Etki sayacı: tamamlanan (teslim edilen) rezervasyonlardan hesaplanır.
    /// Toplam tasarruf = Σ (normal fiyat − indirimli fiyat), tahmini gıda = paket sayısı × 0,8 kg.
    /// </summary>
    public class ImpactService : IImpactService
    {
        private readonly AppDbContext _db;

        public ImpactService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ImpactStatsViewModel> GetSiteStatsAsync()
        {
            var completed = _db.Reservations.AsNoTracking().Where(r => r.Status == ReservationStatus.Completed);
            return await CalculateAsync(completed);
        }

        private static async Task<ImpactStatsViewModel> CalculateAsync(IQueryable<Models.Entities.Reservation> completed)
        {
            var count = await completed.CountAsync();
            var savings = await completed.SumAsync(r => (decimal?)(r.Package.OriginalPrice - r.Package.DiscountedPrice)) ?? 0m;
            return new ImpactStatsViewModel
            {
                CompletedPackages = count,
                TotalSavings = savings,
                EstimatedKg = count * IImpactService.KgPerPackage
            };
        }

        public async Task<UserImpactViewModel> GetUserImpactAsync(string userId)
        {
            var user = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == userId);
            var completed = _db.Reservations.AsNoTracking().Where(r => r.UserId == userId && r.Status == ReservationStatus.Completed);
            var stats = await CalculateAsync(completed);

            var reviewCount = await _db.Reviews.CountAsync(r => r.UserId == userId);
            var favoriteCount = await _db.Favorites.CountAsync(f => f.UserId == userId);
            var distinctBusinesses = await completed.Select(r => r.Package.BusinessId).Distinct().CountAsync();

            // Rozetler (ekstra özellik): her rozet bir hedef sayısına göre kazanılır.
            var badges = new List<BadgeViewModel>
            {
                Badge("İlk Lokma", "İlk paketini teslim al.", "bi-egg-fried", stats.CompletedPackages, 1, "paket"),
                Badge("Gıda Dostu", "5 paket kurtar.", "bi-heart", stats.CompletedPackages, 5, "paket"),
                Badge("İsraf Avcısı", "15 paket kurtar.", "bi-trophy", stats.CompletedPackages, 15, "paket"),
                Badge("Tasarruf Ustası", "Toplamda 500 ₺ tasarruf et.", "bi-piggy-bank", (int)stats.TotalSavings, 500, "₺"),
                Badge("Kaşif", "3 farklı işletmeden paket al.", "bi-compass", distinctBusinesses, 3, "işletme"),
                Badge("Yorumcu", "3 işletmeyi puanla.", "bi-chat-heart", reviewCount, 3, "puan")
            };

            return new UserImpactViewModel
            {
                FullName = user.FullName,
                Stats = stats,
                Badges = badges,
                FavoriteCount = favoriteCount
            };
        }

        private static BadgeViewModel Badge(string name, string description, string icon, int current, int target, string unit) => new()
        {
            Name = name,
            Description = description,
            IconClass = icon,
            Earned = current >= target,
            Progress = Math.Min(100, target == 0 ? 100 : current * 100 / target),
            ProgressText = $"{Math.Min(current, target)} / {target} {unit}"
        };
    }
}
