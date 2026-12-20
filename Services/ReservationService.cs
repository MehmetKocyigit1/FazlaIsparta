using System.Security.Cryptography;
using FazlaISPARTA.Data;
using FazlaISPARTA.Helpers;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Models.Enums;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Reservations;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class ReservationService : IReservationService
    {
        public const int NoShowLimit = 3;
        public const int BanDays = 7;
        public static readonly TimeSpan CancelDeadline = TimeSpan.FromHours(1);

        private readonly AppDbContext _db;
        private readonly ITimeService _time;
        private readonly ILogger<ReservationService> _logger;

        public ReservationService(AppDbContext db, ITimeService time, ILogger<ReservationService> logger)
        {
            _db = db;
            _time = time;
            _logger = logger;
        }

        // =====================================================================
        // Rezervasyon (kullanıcı)
        // =====================================================================

        public async Task<ReserveResultViewModel> ReserveAsync(string userId, int packageId)
        {
            var now = _time.UtcNow;

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return Fail("Oturumunuz bulunamadı. Lütfen tekrar giriş yapın.");

            if (user.BannedUntil.HasValue && user.BannedUntil > now)
                return Fail($"Teslim almaya gelmediğiniz rezervasyonlar nedeniyle {_time.FormatDateTime(user.BannedUntil.Value)} tarihine kadar rezervasyon yapamazsınız.");

            var package = await _db.Packages.Include(p => p.Business).FirstOrDefaultAsync(p => p.Id == packageId);
            if (package == null || !package.Business.IsApproved)
                return Fail("Paket bulunamadı.");

            if (package.Status != PackageStatus.Active || package.RemainingQuantity <= 0)
                return Fail("Bu paket artık satışta değil.", package.RemainingQuantity);

            if (now >= package.PickupEndUtc)
                return Fail("Bu paketin teslim saati geçti.");

            // Öğrenciye özel paket: sadece okul e-postasıyla doğrulanmış kullanıcılar alabilir.
            if (package.IsStudentOnly && !user.IsStudentVerified)
                return Fail("Bu paket öğrencilere özel. Rezerve etmek için önce öğrenci doğrulamasını yapın (Hesabım > Öğrenci doğrulama).", package.RemainingQuantity);

            bool alreadyReserved = await _db.Reservations.AnyAsync(r =>
                r.PackageId == packageId && r.UserId == userId && r.Status == ReservationStatus.Pending);
            if (alreadyReserved)
                return Fail("Bu pakette zaten bekleyen bir rezervasyonunuz var. Rezervasyonlarım sayfasından görebilirsiniz.", package.RemainingQuantity);

            // Ödenecek tutar rezervasyon anında sabitlenir: doğrulanmış öğrenciye öğrenci fiyatı (varsa) uygulanır.
            bool isStudentPrice = user.IsStudentVerified && package.StudentPrice.HasValue;
            decimal price = isStudentPrice ? package.StudentPrice!.Value : package.DiscountedPrice;

            // Stok düş. Son paket gittiyse durum "Tükendi" olur.
            package.RemainingQuantity -= 1;
            if (package.RemainingQuantity == 0)
                package.Status = PackageStatus.SoldOut;

            var reservation = new Reservation
            {
                PackageId = package.Id,
                UserId = userId,
                PickupCode = await GenerateUniqueCodeAsync(package.Id),
                Price = price,
                IsStudentPrice = isStudentPrice,
                Status = ReservationStatus.Pending,
                CreatedAt = now
            };
            _db.Reservations.Add(reservation);

            try
            {
                // Package'taki RowVersion sayesinde EF, UPDATE cümlesine "WHERE RowVersion = <okuduğumuz değer>" ekler.
                // Biz okuduktan sonra başka biri bu paketi güncellediyse hiçbir satır etkilenmez ve
                // DbUpdateConcurrencyException fırlatılır. Böylece son paket iki kişiye birden satılamaz.
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Fail("Paket az önce tükendi ya da aynı anda başka biri rezerve etti. Sayfayı yenileyip tekrar deneyin.");
            }

            return new ReserveResultViewModel
            {
                Success = true,
                Message = isStudentPrice
                    ? $"Rezervasyonunuz öğrenci fiyatıyla ({HtmlHelperExtensions.FormatPrice(price)}) alındı! Teslim saatinde işletmeye bu kodu söyleyin."
                    : "Rezervasyonunuz alındı! Teslim saatinde işletmeye bu kodu söyleyin.",
                PickupCode = reservation.PickupCode,
                Remaining = package.RemainingQuantity
            };

            static ReserveResultViewModel Fail(string message, int remaining = 0) =>
                new() { Success = false, Message = message, Remaining = remaining };
        }

        /// <summary>Paket içinde benzersiz, 6 haneli rastgele kod üretir.</summary>
        private async Task<string> GenerateUniqueCodeAsync(int packageId)
        {
            var used = await _db.Reservations.Where(r => r.PackageId == packageId).Select(r => r.PickupCode).ToListAsync();
            string code;
            do
            {
                code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            } while (used.Contains(code));
            return code;
        }

        public async Task<ServiceResult> CancelAsync(string userId, int reservationId)
        {
            var reservation = await _db.Reservations.Include(r => r.Package)
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.UserId == userId);
            if (reservation == null) return ServiceResult.Fail("Rezervasyon bulunamadı.");
            if (reservation.Status != ReservationStatus.Pending) return ServiceResult.Fail("Bu rezervasyon iptal edilemez.");

            var now = _time.UtcNow;
            if (now > reservation.Package.PickupStartUtc - CancelDeadline)
                return ServiceResult.Fail("Teslim saatine 1 saatten az kaldığı için rezervasyon artık iptal edilemez.");

            reservation.Status = ReservationStatus.Cancelled;

            // Stoku geri ekle. Paket tükenmişse tekrar satışa açılır (kapatılmadıysa).
            var package = reservation.Package;
            package.RemainingQuantity += 1;
            if (package.Status == PackageStatus.SoldOut && package.PickupEndUtc > now)
                package.Status = PackageStatus.Active;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ServiceResult.Fail("İşlem sırasında paket güncellendi. Lütfen tekrar deneyin.");
            }
            return ServiceResult.Ok("Rezervasyonunuz iptal edildi.");
        }

        public async Task<MyReservationsViewModel> GetMyReservationsAsync(string userId)
        {
            var now = _time.UtcNow;
            var user = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == userId);

            var list = await _db.Reservations.AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new MyReservationViewModel
                {
                    Id = r.Id,
                    PackageId = r.PackageId,
                    PackageTitle = r.Package.Title,
                    BusinessId = r.Package.BusinessId,
                    BusinessName = r.Package.Business.Name,
                    BusinessAddress = r.Package.Business.Address,
                    PickupCode = r.PickupCode,
                    Status = r.Status,
                    PickupStartUtc = r.Package.PickupStartUtc,
                    PickupEndUtc = r.Package.PickupEndUtc,
                    OriginalPrice = r.Package.OriginalPrice,
                    Price = r.Price,
                    IsStudentPrice = r.IsStudentPrice,
                    MyRating = r.Review != null ? r.Review.Rating : null,
                    CreatedAtUtc = r.CreatedAt
                })
                .ToListAsync();

            foreach (var r in list)
            {
                r.PickupText = _time.FormatPickupRange(r.PickupStartUtc, r.PickupEndUtc);
                r.CreatedText = _time.FormatDateTime(r.CreatedAtUtc);
                r.CanCancel = r.Status == ReservationStatus.Pending && now <= r.PickupStartUtc - CancelDeadline;
                r.CanReview = r.Status == ReservationStatus.Completed && r.MyRating == null;
            }

            return new MyReservationsViewModel
            {
                Active = list.Where(r => r.Status == ReservationStatus.Pending).OrderBy(r => r.PickupStartUtc).ToList(),
                Past = list.Where(r => r.Status != ReservationStatus.Pending).ToList(),
                NoShowCount = user.NoShowCount,
                BannedUntilUtc = user.BannedUntil > now ? user.BannedUntil : null,
                BannedUntilText = user.BannedUntil > now ? _time.FormatDateTime(user.BannedUntil!.Value) : null
            };
        }

        public async Task<ActiveReservationSummaryViewModel> GetActiveSummaryAsync(string userId)
        {
            var now = _time.UtcNow;
            var active = await _db.Reservations.AsNoTracking()
                .Where(r => r.UserId == userId && r.Status == ReservationStatus.Pending && r.Package.PickupEndUtc > now)
                .Select(r => r.Package.PickupStartUtc)
                .OrderBy(t => t)
                .ToListAsync();

            return new ActiveReservationSummaryViewModel
            {
                Count = active.Count,
                NextPickupTime = active.Count > 0 ? _time.FormatTime(active[0]) : null
            };
        }

        public async Task<ServiceResult> AddReviewAsync(string userId, ReviewFormViewModel model)
        {
            var reservation = await _db.Reservations.Include(r => r.Package).Include(r => r.Review)
                .FirstOrDefaultAsync(r => r.Id == model.ReservationId && r.UserId == userId);

            if (reservation == null) return ServiceResult.Fail("Rezervasyon bulunamadı.");
            if (reservation.Status != ReservationStatus.Completed)
                return ServiceResult.Fail("Sadece teslim aldığınız paketler için puan verebilirsiniz.");
            if (reservation.Review != null)
                return ServiceResult.Fail("Bu rezervasyon için zaten puan verdiniz.");

            _db.Reviews.Add(new Review
            {
                ReservationId = reservation.Id,
                BusinessId = reservation.Package.BusinessId,
                UserId = userId,
                Rating = model.Rating!.Value,
                Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim()
            });
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Teşekkürler! Puanınız kaydedildi.");
        }

        // =====================================================================
        // İşletme paneli
        // =====================================================================

        public async Task<PickupVerifyResultViewModel> VerifyPickupCodeAsync(int businessId, string code)
        {
            code = (code ?? string.Empty).Replace(" ", string.Empty).Trim();
            if (code.Length != 6 || !code.All(char.IsDigit))
                return new PickupVerifyResultViewModel { Message = "Teslim kodu 6 haneli bir sayı olmalıdır." };

            // Sahiplik: sadece bu işletmenin paketlerine ait bekleyen rezervasyonlar aranır.
            var reservation = await _db.Reservations
                .Include(r => r.Package).Include(r => r.User)
                .Where(r => r.PickupCode == code && r.Status == ReservationStatus.Pending && r.Package.BusinessId == businessId)
                .OrderBy(r => r.Package.PickupStartUtc)
                .FirstOrDefaultAsync();

            if (reservation == null)
                return new PickupVerifyResultViewModel { Message = "Bu koda ait bekleyen bir rezervasyon bulunamadı." };

            reservation.Status = ReservationStatus.Completed;
            reservation.CompletedAt = _time.UtcNow;
            await _db.SaveChangesAsync();

            return new PickupVerifyResultViewModel
            {
                Success = true,
                Message = "Kod doğrulandı. Paketi teslim edebilirsiniz.",
                Customer = reservation.User.FullName,
                Package = reservation.Package.Title
            };
        }

        public Task<DataTablesResponse<ReservationRow>> GetBusinessTableAsync(int businessId, DataTablesRequest request) =>
            GetTableAsync(_db.Reservations.Where(r => r.Package.BusinessId == businessId), request);

        public Task<DataTablesResponse<ReservationRow>> GetAdminTableAsync(DataTablesRequest request) =>
            GetTableAsync(_db.Reservations, request);

        /// <summary>İşletme ve admin tablolarının ortak sorgusu: arama, sıralama ve sayfalama SQL'de yapılır.</summary>
        private async Task<DataTablesResponse<ReservationRow>> GetTableAsync(IQueryable<Reservation> baseQuery, DataTablesRequest request)
        {
            baseQuery = baseQuery.AsNoTracking();
            var total = await baseQuery.CountAsync();

            var query = baseQuery;
            if (request.SearchValue is { } s)
            {
                query = query.Where(r => r.PickupCode.Contains(s)
                                         || r.User.FullName.Contains(s)
                                         || r.User.Email!.Contains(s)
                                         || r.Package.Title.Contains(s)
                                         || r.Package.Business.Name.Contains(s));
            }
            var filtered = await query.CountAsync();

            query = (request.OrderColumn, request.OrderDescending) switch
            {
                ("pickupCode", false) => query.OrderBy(r => r.PickupCode),
                ("pickupCode", true) => query.OrderByDescending(r => r.PickupCode),
                ("customer", false) => query.OrderBy(r => r.User.FullName),
                ("customer", true) => query.OrderByDescending(r => r.User.FullName),
                ("business", false) => query.OrderBy(r => r.Package.Business.Name),
                ("business", true) => query.OrderByDescending(r => r.Package.Business.Name),
                ("package", false) => query.OrderBy(r => r.Package.Title),
                ("package", true) => query.OrderByDescending(r => r.Package.Title),
                ("pickup", false) => query.OrderBy(r => r.Package.PickupStartUtc),
                ("pickup", true) => query.OrderByDescending(r => r.Package.PickupStartUtc),
                ("status", false) => query.OrderBy(r => r.Status),
                ("status", true) => query.OrderByDescending(r => r.Status),
                ("createdAt", false) => query.OrderBy(r => r.CreatedAt),
                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            var rows = await query.Skip(request.Start).Take(request.SafeLength)
                .Select(r => new
                {
                    r.Id, r.PickupCode, Customer = r.User.FullName, Business = r.Package.Business.Name,
                    Package = r.Package.Title, r.Package.PickupStartUtc, r.Package.PickupEndUtc, r.CreatedAt, r.Status,
                    r.Price, r.IsStudentPrice
                })
                .ToListAsync();

            return new DataTablesResponse<ReservationRow>
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(r => new ReservationRow
                {
                    Id = r.Id,
                    PickupCode = r.PickupCode,
                    Customer = r.Customer,
                    Business = r.Business,
                    Package = r.Package,
                    Pickup = _time.FormatPickupRange(r.PickupStartUtc, r.PickupEndUtc),
                    CreatedAt = _time.FormatDateTime(r.CreatedAt),
                    Price = HtmlHelperExtensions.FormatPrice(r.Price),
                    IsStudentPrice = r.IsStudentPrice,
                    Status = r.Status.ToString(),
                    StatusText = StatusText(r.Status)
                })
            };
        }

        public async Task<List<ReservationRow>> GetTodaysForBusinessAsync(int businessId)
        {
            var (start, end) = _time.TodayRangeUtc();
            var rows = await _db.Reservations.AsNoTracking()
                .Where(r => r.Package.BusinessId == businessId && r.Package.PickupStartUtc >= start && r.Package.PickupStartUtc < end)
                .OrderBy(r => r.Status).ThenBy(r => r.Package.PickupStartUtc)
                .Select(r => new { r.Id, r.PickupCode, Customer = r.User.FullName, Package = r.Package.Title, r.Package.PickupStartUtc, r.Package.PickupEndUtc, r.Status, r.Price, r.IsStudentPrice })
                .Take(20)
                .ToListAsync();

            return rows.Select(r => new ReservationRow
            {
                Id = r.Id,
                PickupCode = r.PickupCode,
                Customer = r.Customer,
                Package = r.Package,
                Pickup = _time.FormatPickupRange(r.PickupStartUtc, r.PickupEndUtc),
                Price = HtmlHelperExtensions.FormatPrice(r.Price),
                IsStudentPrice = r.IsStudentPrice,
                Status = r.Status.ToString(),
                StatusText = StatusText(r.Status)
            }).ToList();
        }

        public static string StatusText(ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => "Bekliyor",
            ReservationStatus.Completed => "Teslim edildi",
            ReservationStatus.Cancelled => "İptal edildi",
            ReservationStatus.NoShow => "Gelmedi",
            _ => status.ToString()
        };

        // =====================================================================
        // Otomasyon (BackgroundService)
        // =====================================================================

        public async Task<(int ClosedPackages, int NoShows)> ProcessExpiredAsync(CancellationToken cancellationToken = default)
        {
            var now = _time.UtcNow;

            // 1) Teslim bitiş saati geçen aktif / tükenmiş paketleri kapat.
            var expiredPackages = await _db.Packages
                .Where(p => (p.Status == PackageStatus.Active || p.Status == PackageStatus.SoldOut) && p.PickupEndUtc < now)
                .ToListAsync(cancellationToken);
            foreach (var p in expiredPackages)
                p.Status = PackageStatus.Closed;

            // 2) Teslim saati geçtiği halde bekleyen rezervasyonlar → "Gelmedi". Kullanıcının sayacı artar.
            var noShows = await _db.Reservations
                .Include(r => r.User)
                .Where(r => r.Status == ReservationStatus.Pending && r.Package.PickupEndUtc < now)
                .ToListAsync(cancellationToken);

            foreach (var r in noShows)
            {
                r.Status = ReservationStatus.NoShow;
                r.User.NoShowCount += 1;

                // 3 kez gelmeyen kullanıcı 7 gün rezervasyon yapamaz; sayaç sıfırlanır.
                if (r.User.NoShowCount >= NoShowLimit)
                {
                    r.User.BannedUntil = now.AddDays(BanDays);
                    r.User.NoShowCount = 0;
                    _logger.LogInformation("Kullanıcı {UserId} {Days} gün rezervasyon yasağı aldı.", r.UserId, BanDays);
                }
            }

            if (expiredPackages.Count > 0 || noShows.Count > 0)
                await _db.SaveChangesAsync(cancellationToken);

            return (expiredPackages.Count, noShows.Count);
        }
    }
}
