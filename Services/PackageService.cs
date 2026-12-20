using System.Globalization;
using FazlaISPARTA.Data;
using FazlaISPARTA.Helpers;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Packages;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class PackageService : IPackageService
    {
        private static readonly CultureInfo Tr = new("tr-TR");
        private readonly AppDbContext _db;
        private readonly ITimeService _time;

        public PackageService(AppDbContext db, ITimeService time)
        {
            _db = db;
            _time = time;
        }

        /// <summary>Public sitede görünebilecek paketler: onaylı işletmenin, teslim saati geçmemiş, aktif ya da tükenmiş paketleri.</summary>
        private IQueryable<Package> PublicPackages()
        {
            var now = _time.UtcNow;
            return _db.Packages.AsNoTracking()
                .Where(p => p.Business.IsApproved
                            && p.PickupEndUtc > now
                            && (p.Status == PackageStatus.Active || p.Status == PackageStatus.SoldOut));
        }

        /// <summary>Entity → kart ViewModel dönüşümü (SQL'e çevrilebilen projeksiyon).</summary>
        private static IQueryable<PackageCardViewModel> ToCards(IQueryable<Package> query) =>
            query.Select(p => new PackageCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                BusinessId = p.BusinessId,
                BusinessName = p.Business.Name,
                BusinessLogoPath = p.Business.LogoPath,
                District = p.Business.District,
                CategoryName = p.Category.Name,
                CategoryIcon = p.Category.IconClass,
                OriginalPrice = p.OriginalPrice,
                DiscountedPrice = p.DiscountedPrice,
                StudentPrice = p.StudentPrice,
                IsStudentOnly = p.IsStudentOnly,
                StudentPerk = p.StudentPerk,
                RemainingQuantity = p.RemainingQuantity,
                PickupStartUtc = p.PickupStartUtc,
                PickupEndUtc = p.PickupEndUtc,
                Status = p.Status,
                AverageRating = p.Business.Reviews.Average(r => (double?)r.Rating)
            });

        private List<PackageCardViewModel> FillPickupText(List<PackageCardViewModel> cards)
        {
            foreach (var c in cards)
                c.PickupText = _time.FormatPickupRange(c.PickupStartUtc, c.PickupEndUtc);
            return cards;
        }

        public async Task<PagedResult<PackageCardViewModel>> SearchAsync(PackageFilterViewModel filter)
        {
            var query = PublicPackages();

            if (!string.IsNullOrWhiteSpace(filter.Category))
                query = query.Where(p => p.Category.Slug == filter.Category && p.Category.IsActive);

            if (!string.IsNullOrWhiteSpace(filter.District))
                query = query.Where(p => p.Business.District == filter.District);

            if (filter.Student)
                query = query.Where(p => p.StudentPrice != null || p.IsStudentOnly || p.StudentPerk != null);

            if (filter.MaxPrice.HasValue && filter.MaxPrice > 0)
                query = query.Where(p => p.DiscountedPrice <= filter.MaxPrice.Value);

            // Tükenen paketler her zaman sona.
            var ordered = query.OrderBy(p => p.Status == PackageStatus.SoldOut ? 1 : 0);
            ordered = filter.Sort switch
            {
                "cheapest" => ordered.ThenBy(p => p.DiscountedPrice),
                "discount" => ordered.ThenByDescending(p => (p.OriginalPrice - p.DiscountedPrice) / p.OriginalPrice),
                _ => ordered.ThenByDescending(p => p.CreatedAt)
            };

            // Server side paging: önce toplam sayı, sonra sadece istenen sayfa (Skip/Take) veritabanından çekilir.
            var total = await query.CountAsync();
            var pageSize = PackageFilterViewModel.PageSize;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            var page = Math.Clamp(filter.Page, 1, totalPages);

            var items = await ToCards(ordered.ThenBy(p => p.Id))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<PackageCardViewModel>
            {
                Items = FillPickupText(items),
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<PackageDetailsViewModel?> GetDetailsAsync(int id, string? userId)
        {
            var package = await _db.Packages.AsNoTracking()
                .Include(p => p.Business).ThenInclude(b => b.Hours)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && p.Business.IsApproved);
            if (package == null) return null;

            var card = (await ToCards(_db.Packages.Where(p => p.Id == id)).ToListAsync()).First();
            FillPickupText(new List<PackageCardViewModel> { card });

            var (isOpen, openText) = BusinessHoursHelper.GetStatus(package.Business.Hours, _time.LocalNow);
            var now = _time.UtcNow;

            string? myCode = null;
            bool isStudent = false;
            if (userId != null)
            {
                isStudent = await _db.Users.AnyAsync(u => u.Id == userId && u.IsStudentVerified);
                myCode = await _db.Reservations
                    .Where(r => r.PackageId == id && r.UserId == userId && r.Status == ReservationStatus.Pending)
                    .Select(r => r.PickupCode)
                    .FirstOrDefaultAsync();
            }

            return new PackageDetailsViewModel
            {
                Card = card,
                Description = package.Description,
                AllergenInfo = package.AllergenInfo,
                BusinessAddress = package.Business.Address,
                BusinessPhone = package.Business.Phone,
                IsOpenNow = isOpen,
                OpenStatusText = openText,
                ReviewCount = await _db.Reviews.CountAsync(r => r.BusinessId == package.BusinessId),
                IsAvailable = package.Status == PackageStatus.Active && package.RemainingQuantity > 0 && package.PickupEndUtc > now,
                MyPickupCode = myCode,
                IsStudentVerified = isStudent
            };
        }

        public async Task<List<PackageCardViewModel>> GetTodaysDealsAsync(int count)
        {
            var (_, todayEnd) = _time.TodayRangeUtc();
            var items = await ToCards(PublicPackages()
                    .Where(p => p.Status == PackageStatus.Active && p.PickupStartUtc < todayEnd)
                    .OrderBy(p => p.PickupEndUtc))
                .Take(count)
                .ToListAsync();
            return FillPickupText(items);
        }

        public async Task<List<PackageCardViewModel>> GetFavoriteDealsAsync(string userId, int count)
        {
            var items = await ToCards(PublicPackages()
                    .Where(p => p.Status == PackageStatus.Active && p.Business.Favorites.Any(f => f.UserId == userId))
                    .OrderBy(p => p.PickupEndUtc))
                .Take(count)
                .ToListAsync();
            return FillPickupText(items);
        }

        public async Task<List<PackageCardViewModel>> GetActiveByBusinessAsync(int businessId)
        {
            var items = await ToCards(PublicPackages()
                    .Where(p => p.BusinessId == businessId)
                    .OrderBy(p => p.Status == PackageStatus.SoldOut ? 1 : 0).ThenBy(p => p.PickupStartUtc))
                .ToListAsync();
            return FillPickupText(items);
        }

        // =====================================================================
        // İşletme paneli
        // =====================================================================

        public async Task<DataTablesResponse<BusinessPackageRow>> GetBusinessTableAsync(int businessId, DataTablesRequest request)
        {
            var baseQuery = _db.Packages.AsNoTracking().Where(p => p.BusinessId == businessId);
            var total = await baseQuery.CountAsync();

            var query = baseQuery;
            if (request.SearchValue is { } search)
                query = query.Where(p => p.Title.Contains(search) || p.Category.Name.Contains(search));

            var filtered = await query.CountAsync();

            query = (request.OrderColumn, request.OrderDescending) switch
            {
                ("title", false) => query.OrderBy(p => p.Title),
                ("title", true) => query.OrderByDescending(p => p.Title),
                ("category", false) => query.OrderBy(p => p.Category.Name),
                ("category", true) => query.OrderByDescending(p => p.Category.Name),
                ("price", false) => query.OrderBy(p => p.DiscountedPrice),
                ("price", true) => query.OrderByDescending(p => p.DiscountedPrice),
                ("pickup", false) => query.OrderBy(p => p.PickupStartUtc),
                ("status", false) => query.OrderBy(p => p.Status),
                ("status", true) => query.OrderByDescending(p => p.Status),
                _ => query.OrderByDescending(p => p.PickupStartUtc)
            };

            var page = await query.Skip(request.Start).Take(request.SafeLength)
                .Select(p => new
                {
                    p.Id, p.Title, Category = p.Category.Name, p.OriginalPrice, p.DiscountedPrice, p.StudentPrice, p.IsStudentOnly, p.StudentPerk,
                    p.TotalQuantity, p.RemainingQuantity, p.PickupStartUtc, p.PickupEndUtc, p.Status,
                    HasReservations = p.Reservations.Any()
                })
                .ToListAsync();

            var now = _time.UtcNow;
            return new DataTablesResponse<BusinessPackageRow>
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = page.Select(p => new BusinessPackageRow
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category,
                    Price = $"{p.DiscountedPrice.ToString("N2", Tr)} ₺ ({p.OriginalPrice.ToString("N2", Tr)} ₺)",
                    StudentInfo = StudentSummary(p.StudentPrice, p.IsStudentOnly, p.StudentPerk),
                    Stock = $"{p.RemainingQuantity} / {p.TotalQuantity}",
                    Pickup = _time.FormatPickupRange(p.PickupStartUtc, p.PickupEndUtc),
                    Status = p.Status.ToString(),
                    StatusText = PackageStatusText(p.Status),
                    CanEdit = p.Status != PackageStatus.Closed && p.PickupEndUtc > now,
                    CanDelete = !p.HasReservations
                })
            };
        }

        private static string? StudentSummary(decimal? studentPrice, bool studentOnly, string? perk)
        {
            var parts = new List<string>();
            if (studentPrice.HasValue) parts.Add($"Öğrenci fiyatı {studentPrice.Value.ToString("N2", Tr)} ₺");
            if (studentOnly) parts.Add("Sadece öğrenci");
            if (!string.IsNullOrEmpty(perk)) parts.Add("Ekstra: " + perk);
            return parts.Count == 0 ? null : string.Join(" · ", parts);
        }

        public static string PackageStatusText(PackageStatus status) => status switch
        {
            PackageStatus.Active => "Aktif",
            PackageStatus.SoldOut => "Tükendi",
            PackageStatus.Closed => "Kapandı",
            _ => status.ToString()
        };

        public async Task<PackageFormViewModel?> GetFormAsync(int businessId, int packageId)
        {
            // Sahiplik kontrolü: paket bu işletmeye ait değilse null döner (URL'deki Id değiştirilse bile).
            var p = await _db.Packages.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == packageId && x.BusinessId == businessId);
            if (p == null) return null;

            return new PackageFormViewModel
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                Title = p.Title,
                Description = p.Description,
                AllergenInfo = p.AllergenInfo,
                OriginalPrice = p.OriginalPrice,
                DiscountedPrice = p.DiscountedPrice,
                StudentPrice = p.StudentPrice,
                IsStudentOnly = p.IsStudentOnly,
                StudentPerk = p.StudentPerk,
                TotalQuantity = p.TotalQuantity,
                PickupStart = _time.ToLocal(p.PickupStartUtc),
                PickupEnd = _time.ToLocal(p.PickupEndUtc),
                ConfirmsNoExpiredItems = p.ConfirmsNoExpiredItems,
                ReservedCount = p.TotalQuantity - p.RemainingQuantity
            };
        }

        public async Task<ServiceResult> CreateAsync(int businessId, PackageFormViewModel model)
        {
            if (!await _db.Categories.AnyAsync(c => c.Id == model.CategoryId && c.IsActive))
                return ServiceResult.Fail("Geçerli bir kategori seçin.");

            var package = new Package
            {
                BusinessId = businessId,
                CategoryId = model.CategoryId!.Value,
                Title = model.Title.Trim(),
                Description = model.Description?.Trim(),
                AllergenInfo = model.AllergenInfo?.Trim(),
                OriginalPrice = model.OriginalPrice!.Value,
                DiscountedPrice = model.DiscountedPrice!.Value,
                StudentPrice = model.StudentPrice,
                IsStudentOnly = model.IsStudentOnly,
                StudentPerk = string.IsNullOrWhiteSpace(model.StudentPerk) ? null : model.StudentPerk.Trim(),
                TotalQuantity = model.TotalQuantity!.Value,
                RemainingQuantity = model.TotalQuantity!.Value,
                PickupStartUtc = _time.ToUtc(model.PickupStart!.Value),
                PickupEndUtc = _time.ToUtc(model.PickupEnd!.Value),
                ConfirmsNoExpiredItems = model.ConfirmsNoExpiredItems,
                Status = PackageStatus.Active
            };

            _db.Packages.Add(package);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Paket yayınlandı.");
        }

        public async Task<ServiceResult> UpdateAsync(int businessId, PackageFormViewModel model)
        {
            var package = await _db.Packages.FirstOrDefaultAsync(p => p.Id == model.Id && p.BusinessId == businessId);
            if (package == null) return ServiceResult.Fail("Paket bulunamadı.");
            if (package.Status == PackageStatus.Closed) return ServiceResult.Fail("Kapanmış bir paket düzenlenemez.");

            if (!await _db.Categories.AnyAsync(c => c.Id == model.CategoryId && c.IsActive))
                return ServiceResult.Fail("Geçerli bir kategori seçin.");

            var reserved = package.TotalQuantity - package.RemainingQuantity;
            if (model.TotalQuantity!.Value < reserved)
                return ServiceResult.Fail($"Bu paketten {reserved} adet rezerve edildi. Adet bundan az olamaz.");

            package.CategoryId = model.CategoryId!.Value;
            package.Title = model.Title.Trim();
            package.Description = model.Description?.Trim();
            package.AllergenInfo = model.AllergenInfo?.Trim();
            package.OriginalPrice = model.OriginalPrice!.Value;
            package.DiscountedPrice = model.DiscountedPrice!.Value;
            package.StudentPrice = model.StudentPrice;
            package.IsStudentOnly = model.IsStudentOnly;
            package.StudentPerk = string.IsNullOrWhiteSpace(model.StudentPerk) ? null : model.StudentPerk.Trim();
            package.TotalQuantity = model.TotalQuantity.Value;
            package.RemainingQuantity = model.TotalQuantity.Value - reserved;
            package.PickupStartUtc = _time.ToUtc(model.PickupStart!.Value);
            package.PickupEndUtc = _time.ToUtc(model.PickupEnd!.Value);
            package.ConfirmsNoExpiredItems = model.ConfirmsNoExpiredItems;
            package.Status = package.RemainingQuantity > 0 ? PackageStatus.Active : PackageStatus.SoldOut;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // O sırada biri rezervasyon yaptıysa stok değişmiştir; işletme formu yeniden açmalı.
                return ServiceResult.Fail("Paket siz düzenlerken değişti (yeni bir rezervasyon gelmiş olabilir). Lütfen tekrar deneyin.");
            }
            return ServiceResult.Ok("Paket güncellendi.");
        }

        public async Task<ServiceResult> CloseAsync(int businessId, int packageId)
        {
            var package = await _db.Packages.FirstOrDefaultAsync(p => p.Id == packageId && p.BusinessId == businessId);
            if (package == null) return ServiceResult.Fail("Paket bulunamadı.");
            if (package.Status == PackageStatus.Closed) return ServiceResult.Fail("Paket zaten kapalı.");

            package.Status = PackageStatus.Closed;
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Paket satışa kapatıldı. Bekleyen rezervasyonlar teslim alınabilir.");
        }

        public async Task<ServiceResult> DeleteAsync(int businessId, int packageId)
        {
            var package = await _db.Packages.FirstOrDefaultAsync(p => p.Id == packageId && p.BusinessId == businessId);
            if (package == null) return ServiceResult.Fail("Paket bulunamadı.");

            // İş kuralı: rezervasyonu olan paket silinemez (veritabanında da Restrict ile korunuyor).
            if (await _db.Reservations.AnyAsync(r => r.PackageId == packageId))
                return ServiceResult.Fail("Bu pakete ait rezervasyon olduğu için silinemez. Bunun yerine satışa kapatabilirsiniz.");

            _db.Packages.Remove(package);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Paket silindi.");
        }
    }
}
