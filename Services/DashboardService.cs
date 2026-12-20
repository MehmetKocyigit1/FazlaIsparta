using FazlaISPARTA.Data;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;
        private readonly IReservationService _reservations;

        public DashboardService(AppDbContext db, ITimeService time, IReservationService reservations)
        {
            _db = db;
            _time = time;
            _reservations = reservations;
        }

        public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
        {
            var now = _time.UtcNow;
            var userRoleId = await _db.Roles.Where(r => r.Name == AppRoles.User).Select(r => r.Id).FirstOrDefaultAsync();

            var pending = await _db.Businesses.AsNoTracking()
                .Where(b => !b.IsApproved)
                .OrderBy(b => b.CreatedAt)
                .Select(b => new { b.Id, b.Name, Owner = b.Owner.FullName, b.District, b.CreatedAt })
                .Take(10)
                .ToListAsync();

            return new AdminDashboardViewModel
            {
                UserCount = await _db.UserRoles.CountAsync(ur => ur.RoleId == userRoleId),
                BusinessCount = await _db.Businesses.CountAsync(),
                ApprovedBusinessCount = await _db.Businesses.CountAsync(b => b.IsApproved),
                PendingBusinessCount = await _db.Businesses.CountAsync(b => !b.IsApproved),
                ActivePackageCount = await _db.Packages.CountAsync(p => p.Status == PackageStatus.Active && p.PickupEndUtc > now),
                TotalPackageCount = await _db.Packages.CountAsync(),
                ReservationCount = await _db.Reservations.CountAsync(),
                CompletedReservationCount = await _db.Reservations.CountAsync(r => r.Status == ReservationStatus.Completed),
                PendingBusinesses = pending.Select(b => new PendingBusinessItem
                {
                    Id = b.Id, Name = b.Name, Owner = b.Owner, District = b.District, CreatedAt = _time.FormatDateTime(b.CreatedAt)
                }).ToList()
            };
        }

        public async Task<BusinessDashboardViewModel> GetBusinessDashboardAsync(int businessId)
        {
            var (start, end) = _time.TodayRangeUtc();
            var business = await _db.Businesses.AsNoTracking().FirstAsync(b => b.Id == businessId);
            var ratings = _db.Reviews.Where(r => r.BusinessId == businessId);

            return new BusinessDashboardViewModel
            {
                BusinessName = business.Name,
                IsApproved = business.IsApproved,
                TodaysPackageCount = await _db.Packages.CountAsync(p => p.BusinessId == businessId && p.PickupStartUtc >= start && p.PickupStartUtc < end),
                PendingPickupCount = await _db.Reservations.CountAsync(r => r.Package.BusinessId == businessId && r.Status == ReservationStatus.Pending),
                CompletedCount = await _db.Reservations.CountAsync(r => r.Package.BusinessId == businessId && r.Status == ReservationStatus.Completed),
                AverageRating = await ratings.AverageAsync(r => (double?)r.Rating),
                ReviewCount = await ratings.CountAsync(),
                TodaysReservations = await _reservations.GetTodaysForBusinessAsync(businessId)
            };
        }
    }
}
