using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.ViewModels.Packages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.ViewModels.Businesses
{
    public class BusinessCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? LogoPath { get; set; }
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int ActivePackageCount { get; set; }
        public bool IsOpenNow { get; set; }
        public string OpenStatusText { get; set; } = string.Empty;
        public string Initial => string.IsNullOrEmpty(Name) ? "?" : Name.Substring(0, 1).ToUpperInvariant();
    }

    public class BusinessHourDisplay
    {
        public string DayName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public bool IsToday { get; set; }
    }

    public class ReviewDisplayViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public string DateText { get; set; } = string.Empty;
    }

    public class BusinessDetailsViewModel
    {
        public BusinessCardViewModel Card { get; set; } = new();
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public List<BusinessHourDisplay> Hours { get; set; } = new();
        public List<PackageCardViewModel> ActivePackages { get; set; } = new();
        public List<ReviewDisplayViewModel> Reviews { get; set; } = new();
        public bool IsFavorite { get; set; }
        public bool CanFavorite { get; set; }
    }

    /// <summary>İşletme profili düzenleme formu (açılış saatleri dahil).</summary>
    public class BusinessProfileViewModel
    {
        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "İşletme adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "İlçe")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Logo")]
        public IFormFile? Logo { get; set; }

        public string? LogoPath { get; set; }
        public bool IsApproved { get; set; }

        public List<BusinessHourInput> Hours { get; set; } = new();
        public IEnumerable<SelectListItem> Districts { get; set; } = Enumerable.Empty<SelectListItem>();
    }

    public class BusinessHourInput
    {
        public DayOfWeek DayOfWeek { get; set; }
        public string DayName { get; set; } = string.Empty;

        [Display(Name = "Kapalı")]
        public bool IsClosed { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Açılış")]
        public TimeSpan OpenTime { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Kapanış")]
        public TimeSpan CloseTime { get; set; }
    }

    /// <summary>Admin panelindeki işletmeler tablosu satırı (DataTables).</summary>
    public class AdminBusinessRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public int PackageCount { get; set; }
    }
}
