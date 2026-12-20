using FazlaISPARTA.Data;
using FazlaISPARTA.Helpers;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Businesses;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;

        public FavoriteService(AppDbContext db, ITimeService time)
        {
            _db = db;
            _time = time;
        }

        public async Task<ServiceResult<bool>> ToggleAsync(string userId, int businessId)
        {
            if (!await _db.Businesses.AnyAsync(b => b.Id == businessId && b.IsApproved))
                return ServiceResult<bool>.Fail("İşletme bulunamadı.");

            var existing = await _db.Favorites.FindAsync(userId, businessId);
            if (existing != null)
            {
                _db.Favorites.Remove(existing);
                await _db.SaveChangesAsync();
                return ServiceResult<bool>.Ok(false, "İşletme favorilerinizden çıkarıldı.");
            }

            _db.Favorites.Add(new Favorite { UserId = userId, BusinessId = businessId });
            await _db.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true, "İşletme favorilerinize eklendi. Yeni paketleri ana sayfada \"Favorilerinden\" bölümünde göreceksiniz.");
        }

        public async Task<List<BusinessCardViewModel>> GetMyFavoritesAsync(string userId)
        {
            var now = _time.UtcNow;
            var list = await _db.Favorites.AsNoTracking()
                .Where(f => f.UserId == userId && f.Business.IsApproved)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    Card = new BusinessCardViewModel
                    {
                        Id = f.Business.Id,
                        Name = f.Business.Name,
                        District = f.Business.District,
                        Description = f.Business.Description,
                        LogoPath = f.Business.LogoPath,
                        AverageRating = f.Business.Reviews.Average(r => (double?)r.Rating),
                        ReviewCount = f.Business.Reviews.Count,
                        ActivePackageCount = f.Business.Packages.Count(p => p.Status == PackageStatus.Active && p.PickupEndUtc > now)
                    },
                    Hours = f.Business.Hours.ToList()
                })
                .ToListAsync();

            foreach (var item in list)
                (item.Card.IsOpenNow, item.Card.OpenStatusText) = BusinessHoursHelper.GetStatus(item.Hours, _time.LocalNow);

            return list.Select(x => x.Card).ToList();
        }
    }
}
