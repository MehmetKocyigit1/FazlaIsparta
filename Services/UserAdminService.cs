using FazlaISPARTA.Data;
using FazlaISPARTA.Infrastructure;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class UserAdminService : IUserAdminService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;

        public UserAdminService(AppDbContext db, ITimeService time)
        {
            _db = db;
            _time = time;
        }

        public async Task<DataTablesResponse<AdminUserRow>> GetTableAsync(DataTablesRequest request)
        {
            var now = _time.UtcNow;

            // Kullanıcı + rol adı (Identity'nin UserRoles ve Roles tablolarıyla join)
            var baseQuery =
                from u in _db.Users.AsNoTracking()
                join ur in _db.UserRoles on u.Id equals ur.UserId into urs
                from ur in urs.DefaultIfEmpty()
                join r in _db.Roles on ur.RoleId equals r.Id into rs
                from r in rs.DefaultIfEmpty()
                select new { User = u, RoleName = r != null ? r.Name : "" };

            var total = await baseQuery.CountAsync();
            var query = baseQuery;
            if (request.SearchValue is { } s)
                query = query.Where(x => x.User.FullName.Contains(s) || x.User.Email!.Contains(s));
            var filtered = await query.CountAsync();

            query = (request.OrderColumn, request.OrderDescending) switch
            {
                ("fullName", false) => query.OrderBy(x => x.User.FullName),
                ("fullName", true) => query.OrderByDescending(x => x.User.FullName),
                ("email", false) => query.OrderBy(x => x.User.Email),
                ("email", true) => query.OrderByDescending(x => x.User.Email),
                ("role", false) => query.OrderBy(x => x.RoleName),
                ("role", true) => query.OrderByDescending(x => x.RoleName),
                ("noShowCount", false) => query.OrderBy(x => x.User.NoShowCount),
                ("noShowCount", true) => query.OrderByDescending(x => x.User.NoShowCount),
                ("bannedUntil", false) => query.OrderBy(x => x.User.BannedUntil),
                ("bannedUntil", true) => query.OrderByDescending(x => x.User.BannedUntil),
                ("createdAt", false) => query.OrderBy(x => x.User.CreatedAt),
                _ => query.OrderByDescending(x => x.User.CreatedAt)
            };

            var rows = await query.Skip(request.Start).Take(request.SafeLength).ToListAsync();

            return new DataTablesResponse<AdminUserRow>
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(x => new AdminUserRow
                {
                    Id = x.User.Id,
                    FullName = x.User.FullName,
                    Email = x.User.Email ?? "",
                    Role = x.RoleName switch
                    {
                        AppRoles.Admin => "Yönetici",
                        AppRoles.Business => "İşletme",
                        AppRoles.User => "Kullanıcı",
                        _ => "-"
                    },
                    NoShowCount = x.User.NoShowCount,
                    IsStudentVerified = x.User.IsStudentVerified,
                    StudentEmail = x.User.StudentEmail,
                    IsBanned = x.User.BannedUntil > now,
                    BannedUntil = x.User.BannedUntil > now ? _time.FormatDateTime(x.User.BannedUntil!.Value) : null,
                    CreatedAt = _time.FormatDateTime(x.User.CreatedAt)
                })
            };
        }

        public async Task<ServiceResult> UnbanAsync(string userId)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return ServiceResult.Fail("Kullanıcı bulunamadı.");
            if (user.BannedUntil == null || user.BannedUntil <= _time.UtcNow)
                return ServiceResult.Fail("Bu kullanıcının aktif bir yasağı yok.");

            user.BannedUntil = null;
            user.NoShowCount = 0;
            await _db.SaveChangesAsync();
            return ServiceResult.Ok($"{user.FullName} için rezervasyon yasağı kaldırıldı.");
        }
    }
}
