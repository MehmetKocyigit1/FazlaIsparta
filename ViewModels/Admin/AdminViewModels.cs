using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.ViewModels.Admin
{
    public class CategoryFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} {2}–{1} karakter olmalıdır.")]
        [Display(Name = "Kategori adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "İkon")]
        public string IconClass { get; set; } = "bi-basket";

        [Range(0, 999, ErrorMessage = "{0} {1}–{2} arasında olmalıdır.")]
        [Display(Name = "Sıra")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public IEnumerable<SelectListItem> IconOptions { get; set; } = Enumerable.Empty<SelectListItem>();
    }

    public class CategoryListItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Kategori")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Kısa ad (slug)")]
        public string Slug { get; set; } = string.Empty;

        [Display(Name = "İkon")]
        public string IconClass { get; set; } = string.Empty;

        [Display(Name = "Sıra")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        [Display(Name = "Paket sayısı")]
        public int PackageCount { get; set; }
    }

    public class AnnouncementFormViewModel : IValidatableObject
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(120, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "İçerik")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Görsel")]
        public IFormFile? Image { get; set; }
        public string? ImagePath { get; set; }

        [Display(Name = "Görseli kaldır")]
        public bool RemoveImage { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Range(0, 999, ErrorMessage = "{0} {1}–{2} arasında olmalıdır.")]
        [Display(Name = "Sıra")]
        public int DisplayOrder { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Başlangıç tarihi")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Bitiş tarihi")]
        public DateTime? EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
                yield return new ValidationResult("Bitiş tarihi başlangıç tarihinden önce olamaz.", new[] { nameof(EndDate) });
        }
    }

    public class AnnouncementListItemViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Başlık")] public string Title { get; set; } = string.Empty;
        [Display(Name = "Görsel")] public string? ImagePath { get; set; }
        [Display(Name = "Yayın aralığı")] public string DateRange { get; set; } = string.Empty;
        [Display(Name = "Sıra")] public int DisplayOrder { get; set; }
        [Display(Name = "Aktif")] public bool IsActive { get; set; }
    }

    public class FaqFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Soru")]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(2000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Cevap")]
        public string Answer { get; set; } = string.Empty;

        [Range(0, 999, ErrorMessage = "{0} {1}–{2} arasında olmalıdır.")]
        [Display(Name = "Sıra")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    public class FaqListItemViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Soru")] public string Question { get; set; } = string.Empty;
        [Display(Name = "Cevap")] public string Answer { get; set; } = string.Empty;
        [Display(Name = "Sıra")] public int DisplayOrder { get; set; }
        [Display(Name = "Aktif")] public bool IsActive { get; set; }
    }

    public class AdminUserRow
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int NoShowCount { get; set; }
        public string? BannedUntil { get; set; }
        public bool IsBanned { get; set; }
        public bool IsStudentVerified { get; set; }
        public string? StudentEmail { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }

    public class AdminDashboardViewModel
    {
        public int UserCount { get; set; }
        public int BusinessCount { get; set; }
        public int ApprovedBusinessCount { get; set; }
        public int PendingBusinessCount { get; set; }
        public int ActivePackageCount { get; set; }
        public int TotalPackageCount { get; set; }
        public int ReservationCount { get; set; }
        public int CompletedReservationCount { get; set; }
        public List<PendingBusinessItem> PendingBusinesses { get; set; } = new();
    }

    public class PendingBusinessItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
    }

    public class BusinessDashboardViewModel
    {
        public string BusinessName { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public int TodaysPackageCount { get; set; }
        public int PendingPickupCount { get; set; }
        public int CompletedCount { get; set; }
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public List<Reservations.ReservationRow> TodaysReservations { get; set; } = new();
    }
}
