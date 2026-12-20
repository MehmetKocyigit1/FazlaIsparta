using FazlaISPARTA.Data;
using FazlaISPARTA.Models.Entities;
using FazlaISPARTA.Services.Interfaces;
using FazlaISPARTA.ViewModels.Admin;
using FazlaISPARTA.ViewModels.Home;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace FazlaISPARTA.Services
{
    public class FaqService : IFaqService
    {
        private readonly AppDbContext _db;

        public FaqService(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<FaqViewModel>> GetActiveAsync() =>
            _db.FaqItems.AsNoTracking().Where(f => f.IsActive).OrderBy(f => f.DisplayOrder)
                .Select(f => new FaqViewModel { Id = f.Id, Question = f.Question, Answer = f.Answer })
                .ToListAsync();

        public Task<List<FaqListItemViewModel>> GetAllAsync() =>
            _db.FaqItems.AsNoTracking().OrderBy(f => f.DisplayOrder)
                .Select(f => new FaqListItemViewModel { Id = f.Id, Question = f.Question, Answer = f.Answer, DisplayOrder = f.DisplayOrder, IsActive = f.IsActive })
                .ToListAsync();

        public async Task<FaqFormViewModel?> GetFormAsync(int id)
        {
            var f = await _db.FaqItems.FindAsync(id);
            return f == null ? null : new FaqFormViewModel
            {
                Id = f.Id, Question = f.Question, Answer = f.Answer, DisplayOrder = f.DisplayOrder, IsActive = f.IsActive
            };
        }

        public async Task<ServiceResult> SaveAsync(FaqFormViewModel model)
        {
            FaqItem? f;
            if (model.Id.HasValue)
            {
                f = await _db.FaqItems.FindAsync(model.Id.Value);
                if (f == null) return ServiceResult.Fail("Soru bulunamadı.");
            }
            else
            {
                f = new FaqItem();
                _db.FaqItems.Add(f);
            }

            f.Question = model.Question.Trim();
            f.Answer = model.Answer.Trim();
            f.DisplayOrder = model.DisplayOrder;
            f.IsActive = model.IsActive;

            await _db.SaveChangesAsync();
            return ServiceResult.Ok(model.Id.HasValue ? "Soru güncellendi." : "Soru eklendi.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var f = await _db.FaqItems.FindAsync(id);
            if (f == null) return ServiceResult.Fail("Soru bulunamadı.");
            _db.FaqItems.Remove(f);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Soru silindi.");
        }
    }
}
