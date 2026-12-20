using FazlaISPARTA.Data;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.Validation;
using FazlaISPARTA.ViewModels.Shared;
using FazlaISPARTA.ViewModels.Students;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    /// <summary>
    /// Öğrenci doğrulaması. Kullanıcı giriş yaptıktan sonra okul e-postasını girer; adresin üniversite alan adında
    /// (.edu.tr) olduğu ve başka bir hesapta kullanılmadığı kontrol edilir. Doğrulanan kullanıcı öğrenci fiyatlarından
    /// yararlanır ve öğrenciye özel paketleri rezerve edebilir.
    /// Not: Proje kapsamında e-posta gönderimi olmadığı için adrese kod gönderilmez; kontrol alan adı ve tekillik üzerinden yapılır.
    /// </summary>
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;

        public StudentService(AppDbContext db, ITimeService time)
        {
            _db = db;
            _time = time;
        }

        public Task<bool> IsVerifiedAsync(string userId) =>
            _db.Users.AnyAsync(u => u.Id == userId && u.IsStudentVerified);

        public async Task<StudentVerificationViewModel> GetStatusAsync(string userId)
        {
            var user = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == userId);
            return new StudentVerificationViewModel
            {
                IsVerified = user.IsStudentVerified,
                VerifiedEmail = user.StudentEmail,
                VerifiedAtText = user.StudentVerifiedAt.HasValue ? _time.FormatDateTime(user.StudentVerifiedAt.Value) : null,
                // Kayıtta zaten okul e-postası kullandıysa formu onunla doldur.
                StudentEmail = StudentEmailAttribute.IsStudentEmail(user.Email) ? user.Email! : string.Empty
            };
        }

        public async Task<ServiceResult> VerifyAsync(string userId, string studentEmail)
        {
            var email = (studentEmail ?? string.Empty).Trim().ToLowerInvariant();
            if (!StudentEmailAttribute.IsStudentEmail(email))
                return ServiceResult.Fail("Üniversitenin verdiği .edu.tr uzantılı öğrenci e-postanızı girin.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return ServiceResult.Fail("Oturumunuz bulunamadı. Lütfen tekrar giriş yapın.");

            // Bir okul e-postası sadece bir hesapta kullanılabilir (indirimler çoklu hesapla kötüye kullanılmasın).
            bool usedByOther = await _db.Users.AnyAsync(u => u.Id != userId && u.StudentEmail == email);
            if (usedByOther)
                return ServiceResult.Fail("Bu öğrenci e-postası başka bir hesapta doğrulanmış.");

            user.StudentEmail = email;
            user.IsStudentVerified = true;
            user.StudentVerifiedAt = _time.UtcNow;
            await _db.SaveChangesAsync();

            return ServiceResult.Ok("Öğrenci doğrulaman tamamlandı! Artık öğrenci fiyatlarından ve öğrenciye özel paketlerden yararlanabilirsin.");
        }
    }
}
