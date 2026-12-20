using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "{0} zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni hatırla")]
        public bool RememberMe { get; set; }

        /// <summary>Kullanıcı girişi mi, işletme girişi mi? (sayfanın üstündeki sekmeler)</summary>
        public AccountType AccountType { get; set; } = AccountType.User;

        public string? ReturnUrl { get; set; }
    }

    public enum AccountType
    {
        [Display(Name = "Kullanıcı")]
        User = 0,
        [Display(Name = "İşletme")]
        Business = 1
    }

    /// <summary>
    /// Kayıt formu. "İşletme" seçilirse işletme alanları da zorunlu olur; bu koşullu kontrol IValidatableObject ile yapılır.
    /// </summary>
    public class RegisterViewModel : IValidatableObject
    {
        [Display(Name = "Hesap türü")]
        public AccountType AccountType { get; set; } = AccountType.User;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} {2}–{1} karakter olmalıdır.")]
        [Display(Name = "Ad soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} zorunludur.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre (tekrar)")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ---- Sadece işletme kaydında ----
        [StringLength(100)]
        [Display(Name = "İşletme adı")]
        public string? BusinessName { get; set; }

        [Display(Name = "İlçe")]
        public string? District { get; set; }

        [StringLength(250)]
        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        public IEnumerable<SelectListItem> Districts { get; set; } = Enumerable.Empty<SelectListItem>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (AccountType != AccountType.Business) yield break;

            if (string.IsNullOrWhiteSpace(BusinessName))
                yield return new ValidationResult("İşletme adı zorunludur.", new[] { nameof(BusinessName) });
            if (string.IsNullOrWhiteSpace(District))
                yield return new ValidationResult("İlçe seçilmelidir.", new[] { nameof(District) });
            if (string.IsNullOrWhiteSpace(Address))
                yield return new ValidationResult("Adres zorunludur.", new[] { nameof(Address) });
            if (string.IsNullOrWhiteSpace(Phone))
                yield return new ValidationResult("Telefon zorunludur.", new[] { nameof(Phone) });
        }
    }
}
