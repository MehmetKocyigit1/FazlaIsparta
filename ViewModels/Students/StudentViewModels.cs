using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.Validation;

namespace FazlaISPARTA.ViewModels.Students
{
    /// <summary>Öğrenci doğrulama sayfası: mevcut durum + okul e-postası formu.</summary>
    public class StudentVerificationViewModel
    {
        [Required(ErrorMessage = "{0} zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StudentEmail]
        [StringLength(256)]
        [Display(Name = "Öğrenci e-postası")]
        public string StudentEmail { get; set; } = string.Empty;

        public bool IsVerified { get; set; }
        public string? VerifiedEmail { get; set; }
        public string? VerifiedAtText { get; set; }

        /// <summary>Girişten hemen sonra mı açıldı? ("Şimdi değil" bağlantısı gösterilir.)</summary>
        public bool AfterLogin { get; set; }
        public string? ReturnUrl { get; set; }
    }
}
