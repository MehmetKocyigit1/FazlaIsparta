using FazlaISPARTA.Data;
using FazlaISPARTA.Helpers;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Businesses;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;
        private readonly IPackageService _packages;
        private readonly IFileService _files;

        public BusinessService(AppDbContext db, ITimeService time, IPackageService packages, IFileService files)
        {
            _db = db;
            _time = time;
            _packages = packages;
            _files = files;
        }

        public Task<int?> GetIdByOwnerAsync(string ownerUserId) =>
            _db.Businesses.Where(b => b.OwnerUserId == ownerUserId).Select(b => (int?)b.Id).FirstOrDefaultAsync();

        public Task<bool> IsApprovedByOwnerAsync(string ownerUserId) =>
            _db.Businesses.AnyAsync(b => b.OwnerUserId == ownerUserId && b.IsApproved);

        public async Task<List<BusinessCardViewModel>> GetApprovedAsync(string? district)
        {
            var now = _time.UtcNow;
            var query = _db.Businesses.AsNoTracking().Where(b => b.IsApproved);
            if (!string.IsNullOrWhiteSpace(district))
                query = query.Where(b => b.District == district);

            var list = await query
                .OrderBy(b => b.Name)
                .Select(b => new
                {
                    Card = new BusinessCardViewModel
                    {
                        Id = b.Id,
                        Name = b.Name,
                        District = b.District,
                        Description = b.Description,
                        LogoPath = b.LogoPath,
                        AverageRating = b.Reviews.Average(r => (double?)r.Rating),
                        ReviewCount = b.Reviews.Count,
                        ActivePackageCount = b.Packages.Count(p => p.Status == PackageStatus.Active && p.PickupEndUtc > now)
                    },
                    Hours = b.Hours.ToList()
                })
                .ToListAsync();

            var localNow = _time.LocalNow;
            foreach (var item in list)
            {
                (item.Card.IsOpenNow, item.Card.OpenStatusText) = BusinessHoursHelper.GetStatus(item.Hours, localNow);
            }

            // Aktif paketi olanlar önce
            return list.Select(x => x.Card).OrderByDescending(c => c.ActivePackageCount > 0).ThenBy(c => c.Name).ToList();
        }

        public async Task<BusinessDetailsViewModel?> GetDetailsAsync(int id, string? userId, bool canFavorite)
        {
            var b = await _db.Businesses.AsNoTracking()
                .Include(x => x.Hours)
                .FirstOrDefaultAsync(x => x.Id == id && x.IsApproved);
            if (b == null) return null;

            var localNow = _time.LocalNow;
            var (isOpen, openText) = BusinessHoursHelper.GetStatus(b.Hours, localNow);

            var reviews = await _db.Reviews.AsNoTracking()
                .Where(r => r.BusinessId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new { r.User.FullName, r.Rating, r.Comment, r.CreatedAt })
                .ToListAsync();

            var hours = BusinessHoursHelper.WeekOrder.Select(day =>
            {
                var h = b.Hours.FirstOrDefault(x => x.DayOfWeek == day);
                return new BusinessHourDisplay
                {
                    DayName = BusinessHoursHelper.DayName(day),
                    Text = h == null || h.IsClosed ? "Kapalı" : $"{BusinessHoursHelper.Format(h.OpenTime)} – {BusinessHoursHelper.Format(h.CloseTime)}",
                    IsToday = day == localNow.DayOfWeek
                };
            }).ToList();

            return new BusinessDetailsViewModel
            {
                Card = new BusinessCardViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    District = b.District,
                    Description = b.Description,
                    LogoPath = b.LogoPath,
                    AverageRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : null,
                    ReviewCount = reviews.Count,
                    IsOpenNow = isOpen,
                    OpenStatusText = openText
                },
                Address = b.Address,
                Phone = b.Phone,
                Hours = hours,
                ActivePackages = await _packages.GetActiveByBusinessAsync(id),
                Reviews = reviews.Take(20).Select(r => new ReviewDisplayViewModel
                {
                    // Gizlilik: yorumlarda sadece ad ve soyadın baş harfi gösterilir.
                    UserName = ShortName(r.FullName),
                    Rating = r.Rating,
                    Comment = r.Comment,
                    DateText = _time.ToLocal(r.CreatedAt).ToString("d MMM yyyy", new System.Globalization.CultureInfo("tr-TR"))
                }).ToList(),
                CanFavorite = canFavorite,
                IsFavorite = userId != null && await _db.Favorites.AnyAsync(f => f.UserId == userId && f.BusinessId == id)
            };
        }

        private static string ShortName(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return fullName;
            return $"{parts[0]} {parts[^1][0]}.";
        }

        // =====================================================================
        // İşletme profili
        // =====================================================================

        public async Task<BusinessProfileViewModel?> GetProfileAsync(int businessId)
        {
            var b = await _db.Businesses.AsNoTracking().Include(x => x.Hours).FirstOrDefaultAsync(x => x.Id == businessId);
            if (b == null) return null;

            return new BusinessProfileViewModel
            {
                Name = b.Name,
                Description = b.Description,
                Address = b.Address,
                District = b.District,
                Phone = b.Phone,
                LogoPath = b.LogoPath,
                IsApproved = b.IsApproved,
                Hours = BusinessHoursHelper.WeekOrder.Select(day =>
                {
                    var h = b.Hours.FirstOrDefault(x => x.DayOfWeek == day);
                    return new BusinessHourInput
                    {
                        DayOfWeek = day,
                        DayName = BusinessHoursHelper.DayName(day),
                        IsClosed = h?.IsClosed ?? false,
                        OpenTime = h?.OpenTime ?? new TimeSpan(8, 0, 0),
                        CloseTime = h?.CloseTime ?? new TimeSpan(22, 0, 0)
                    };
                }).ToList(),
                Districts = DistrictOptions()
            };
        }

        public static IEnumerable<SelectListItem> DistrictOptions() =>
            Districts.All.Select(d => new SelectListItem(d, d));

        public async Task<ServiceResult> UpdateProfileAsync(int businessId, BusinessProfileViewModel model)
        {
            var b = await _db.Businesses.Include(x => x.Hours).FirstOrDefaultAsync(x => x.Id == businessId);
            if (b == null) return ServiceResult.Fail("İşletme bulunamadı.");

            if (!Districts.All.Contains(model.District))
                return ServiceResult.Fail("Geçerli bir ilçe seçin.");

            foreach (var h in model.Hours.Where(h => !h.IsClosed))
            {
                if (h.CloseTime <= h.OpenTime)
                    return ServiceResult.Fail($"{BusinessHoursHelper.DayName(h.DayOfWeek)} günü için kapanış saati açılış saatinden sonra olmalıdır.");
            }

            if (model.Logo != null)
            {
                var (path, error) = await _files.SaveImageAsync(model.Logo, "logos");
                if (error != null) return ServiceResult.Fail(error);
                _files.Delete(b.LogoPath);
                b.LogoPath = path;
            }

            b.Name = model.Name.Trim();
            b.Description = model.Description?.Trim();
            b.Address = model.Address.Trim();
            b.District = model.District;
            b.Phone = model.Phone.Trim();

            foreach (var input in model.Hours)
            {
                var hour = b.Hours.FirstOrDefault(x => x.DayOfWeek == input.DayOfWeek);
                if (hour == null)
                {
                    hour = new BusinessHour { DayOfWeek = input.DayOfWeek };
                    b.Hours.Add(hour);
                }
                hour.IsClosed = input.IsClosed;
                hour.OpenTime = input.OpenTime;
                hour.CloseTime = input.CloseTime;
            }

            await _db.SaveChangesAsync();
            return ServiceResult.Ok("İşletme bilgileri kaydedildi.");
        }

        // =====================================================================
        // Admin
        // =====================================================================

        public async Task<DataTablesResponse<AdminBusinessRow>> GetAdminTableAsync(DataTablesRequest request, string? status)
        {
            var baseQuery = _db.Businesses.AsNoTracking();
            if (status == "pending") baseQuery = baseQuery.Where(b => !b.IsApproved);
            else if (status == "approved") baseQuery = baseQuery.Where(b => b.IsApproved);

            var total = await baseQuery.CountAsync();
            var query = baseQuery;
            if (request.SearchValue is { } s)
                query = query.Where(b => b.Name.Contains(s) || b.District.Contains(s) || b.Owner.FullName.Contains(s) || b.Owner.Email!.Contains(s));
            var filtered = await query.CountAsync();

            query = (request.OrderColumn, request.OrderDescending) switch
            {
                ("name", false) => query.OrderBy(b => b.Name),
                ("name", true) => query.OrderByDescending(b => b.Name),
                ("owner", false) => query.OrderBy(b => b.Owner.FullName),
                ("owner", true) => query.OrderByDescending(b => b.Owner.FullName),
                ("district", false) => query.OrderBy(b => b.District),
                ("district", true) => query.OrderByDescending(b => b.District),
                ("isApproved", false) => query.OrderBy(b => b.IsApproved),
                ("isApproved", true) => query.OrderByDescending(b => b.IsApproved),
                ("createdAt", false) => query.OrderBy(b => b.CreatedAt),
                _ => query.OrderBy(b => b.IsApproved).ThenByDescending(b => b.CreatedAt)
            };

            var rows = await query.Skip(request.Start).Take(request.SafeLength)
                .Select(b => new
                {
                    b.Id, b.Name, Owner = b.Owner.FullName, b.Owner.Email, b.District, b.Phone, b.CreatedAt, b.IsApproved,
                    PackageCount = b.Packages.Count
                })
                .ToListAsync();

            return new DataTablesResponse<AdminBusinessRow>
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(b => new AdminBusinessRow
                {
                    Id = b.Id, Name = b.Name, Owner = b.Owner, Email = b.Email ?? "", District = b.District, Phone = b.Phone,
                    CreatedAt = _time.FormatDateTime(b.CreatedAt), IsApproved = b.IsApproved, PackageCount = b.PackageCount
                })
            };
        }

        public async Task<ServiceResult> SetApprovalAsync(int businessId, bool approved)
        {
            var b = await _db.Businesses.Include(x => x.Packages).FirstOrDefaultAsync(x => x.Id == businessId);
            if (b == null) return ServiceResult.Fail("İşletme bulunamadı.");

            b.IsApproved = approved;

            // Onayı kaldırılan işletmenin satıştaki paketleri kapatılır (public sitede zaten görünmez olur).
            if (!approved)
            {
                foreach (var p in b.Packages.Where(p => p.Status == PackageStatus.Active || p.Status == PackageStatus.SoldOut))
                    p.Status = PackageStatus.Closed;
            }

            await _db.SaveChangesAsync();
            return ServiceResult.Ok(approved
                ? $"{b.Name} onaylandı. Artık ilan açabilir ve public sitede görünür."
                : $"{b.Name} için onay kaldırıldı. İşletme public sitede görünmeyecek.");
        }
    }
}
