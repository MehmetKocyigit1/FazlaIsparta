using FazlaISPARTA.Data;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Home;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly AppDbContext _db;
        private readonly ITimeService _time;
        private readonly IFileService _files;

        public AnnouncementService(AppDbContext db, ITimeService time, IFileService files)
        {
            _db = db;
            _time = time;
            _files = files;
        }

        /// <summary>Ana sayfada gösterilecek duyurular: aktif ve yayın tarihi aralığında olanlar.</summary>
        public Task<List<AnnouncementViewModel>> GetActiveAsync()
        {
            var now = _time.UtcNow;
            return _db.Announcements.AsNoTracking()
                .Where(a => a.IsActive && (a.StartDate == null || a.StartDate <= now) && (a.EndDate == null || a.EndDate >= now))
                .OrderBy(a => a.DisplayOrder)
                .Select(a => new AnnouncementViewModel { Title = a.Title, Content = a.Content, ImagePath = a.ImagePath })
                .ToListAsync();
        }

        public async Task<List<AnnouncementListItemViewModel>> GetAllAsync()
        {
            var list = await _db.Announcements.AsNoTracking().OrderBy(a => a.DisplayOrder).ToListAsync();
            return list.Select(a => new AnnouncementListItemViewModel
            {
                Id = a.Id,
                Title = a.Title,
                ImagePath = a.ImagePath,
                DisplayOrder = a.DisplayOrder,
                IsActive = a.IsActive,
                DateRange = (a.StartDate, a.EndDate) switch
                {
                    (null, null) => "Süresiz",
                    _ => $"{(a.StartDate.HasValue ? _time.ToLocal(a.StartDate.Value).ToString("dd.MM.yyyy") : "…")} – {(a.EndDate.HasValue ? _time.ToLocal(a.EndDate.Value).ToString("dd.MM.yyyy") : "…")}"
                }
            }).ToList();
        }

        public async Task<AnnouncementFormViewModel?> GetFormAsync(int id)
        {
            var a = await _db.Announcements.FindAsync(id);
            return a == null ? null : new AnnouncementFormViewModel
            {
                Id = a.Id, Title = a.Title, Content = a.Content, ImagePath = a.ImagePath, IsActive = a.IsActive,
                DisplayOrder = a.DisplayOrder,
                StartDate = a.StartDate.HasValue ? _time.ToLocal(a.StartDate.Value).Date : null,
                EndDate = a.EndDate.HasValue ? _time.ToLocal(a.EndDate.Value).Date : null
            };
        }

        public async Task<ServiceResult> SaveAsync(AnnouncementFormViewModel model)
        {
            Announcement? a;
            if (model.Id.HasValue)
            {
                a = await _db.Announcements.FindAsync(model.Id.Value);
                if (a == null) return ServiceResult.Fail("Duyuru bulunamadı.");
            }
            else
            {
                a = new Announcement();
                _db.Announcements.Add(a);
            }

            if (model.Image != null)
            {
                var (path, error) = await _files.SaveImageAsync(model.Image, "announcements");
                if (error != null) return ServiceResult.Fail(error);
                _files.Delete(a.ImagePath);
                a.ImagePath = path;
            }
            else if (model.RemoveImage)
            {
                _files.Delete(a.ImagePath);
                a.ImagePath = null;
            }

            a.Title = model.Title.Trim();
            a.Content = model.Content.Trim();
            a.IsActive = model.IsActive;
            a.DisplayOrder = model.DisplayOrder;
            // Tarihler gün bazında girilir: başlangıç günün başı, bitiş günün sonu (Türkiye saati) → UTC.
            a.StartDate = model.StartDate.HasValue ? _time.ToUtc(model.StartDate.Value.Date) : null;
            a.EndDate = model.EndDate.HasValue ? _time.ToUtc(model.EndDate.Value.Date.AddDays(1).AddSeconds(-1)) : null;

            await _db.SaveChangesAsync();
            return ServiceResult.Ok(model.Id.HasValue ? "Duyuru güncellendi." : "Duyuru eklendi.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var a = await _db.Announcements.FindAsync(id);
            if (a == null) return ServiceResult.Fail("Duyuru bulunamadı.");
            _files.Delete(a.ImagePath);
            _db.Announcements.Remove(a);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Duyuru silindi.");
        }
    }
}
