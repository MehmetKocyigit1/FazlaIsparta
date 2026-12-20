using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.Models.Enums;

namespace FazlaISPARTA.ViewModels.Reservations
{
    /// <summary>AJAX rezervasyon isteğinin JSON cevabı: { success, message, pickupCode, remaining }</summary>
    public class ReserveResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PickupCode { get; set; }
        public int Remaining { get; set; }
    }

    /// <summary>"Rezervasyonlarım" sayfasındaki tek bir rezervasyon.</summary>
    public class MyReservationViewModel
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public string PackageTitle { get; set; } = string.Empty;
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string BusinessAddress { get; set; } = string.Empty;
        public string PickupCode { get; set; } = string.Empty;
        public ReservationStatus Status { get; set; }
        public DateTime PickupStartUtc { get; set; }
        public DateTime PickupEndUtc { get; set; }
        public string PickupText { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedText { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        /// <summary>Teslimde ödenecek tutar (rezervasyon anında sabitlendi).</summary>
        public decimal Price { get; set; }
        public bool IsStudentPrice { get; set; }
        public bool CanCancel { get; set; }
        public bool CanReview { get; set; }
        public int? MyRating { get; set; }
    }

    public class MyReservationsViewModel
    {
        public List<MyReservationViewModel> Active { get; set; } = new();
        public List<MyReservationViewModel> Past { get; set; } = new();
        public DateTime? BannedUntilUtc { get; set; }
        public string? BannedUntilText { get; set; }
        public int NoShowCount { get; set; }
    }

    /// <summary>Puan verme formu.</summary>
    public class ReviewFormViewModel
    {
        [Required]
        public int ReservationId { get; set; }

        [Required(ErrorMessage = "Lütfen bir puan seçin.")]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int? Rating { get; set; }

        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Yorum")]
        public string? Comment { get; set; }
    }

    /// <summary>İşletme ve admin panelindeki rezervasyon tablosu satırı (DataTables).</summary>
    public class ReservationRow
    {
        public int Id { get; set; }
        public string PickupCode { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public string Business { get; set; } = string.Empty;
        public string Package { get; set; } = string.Empty;
        public string Pickup { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public bool IsStudentPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
    }

    /// <summary>Teslim kodu doğrulama (AJAX) cevabı.</summary>
    public class PickupVerifyResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Customer { get; set; }
        public string? Package { get; set; }
    }

    /// <summary>Navbar'daki ActiveReservation ViewComponent'inin modeli.</summary>
    public class ActiveReservationSummaryViewModel
    {
        public int Count { get; set; }
        public string? NextPickupTime { get; set; }
    }
}
