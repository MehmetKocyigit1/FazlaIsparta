using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.ViewModels.Packages
{
    /// <summary>
    /// İşletmenin paket oluşturma/düzenleme formu. DataAnnotations ile sunucu tarafı doğrulama yapılır;
    /// aynı attribute'lar HTML'e data-val-* yazdığı için tarayıcıda da (jQuery Validation Unobtrusive) doğrulanır.
    /// Tarihler formda Türkiye saatiyle girilir, servis UTC'ye çevirir.
    /// </summary>
    public class PackageFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "Kategori")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} {2}–{1} karakter olmalıdır.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Alerjen bilgisi")]
        public string? AllergenInfo { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [Range(1, 10000, ErrorMessage = "{0} {1}–{2} ₺ arasında olmalıdır.")]
        [Display(Name = "Normal fiyat")]
        public decimal? OriginalPrice { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [Range(1, 10000, ErrorMessage = "{0} {1}–{2} ₺ arasında olmalıdır.")]
        [LessThan(nameof(OriginalPrice))]
        [Display(Name = "İndirimli fiyat")]
        public decimal? DiscountedPrice { get; set; }

        // ---- Öğrenci seçenekleri (hepsi isteğe bağlı) ----

        [Range(1, 10000, ErrorMessage = "{0} {1}–{2} ₺ arasında olmalıdır.")]
        [LessThan(nameof(DiscountedPrice))]
        [Display(Name = "Öğrenci fiyatı")]
        public decimal? StudentPrice { get; set; }

        [Display(Name = "Sadece doğrulanmış öğrenciler rezerve edebilsin")]
        public bool IsStudentOnly { get; set; }

        [StringLength(150, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Öğrencilere ekstra")]
        public string? StudentPerk { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [Range(1, 50, ErrorMessage = "{0} {1}–{2} arasında olmalıdır.")]
        [Display(Name = "Paket adedi")]
        public int? TotalQuantity { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [NotInPast]
        [DataType(DataType.DateTime)]
        [Display(Name = "Teslim başlangıcı")]
        public DateTime? PickupStart { get; set; }

        [Required(ErrorMessage = "{0} zorunludur.")]
        [DateGreaterThan(nameof(PickupStart))]
        [DataType(DataType.DateTime)]
        [Display(Name = "Teslim bitişi")]
        public DateTime? PickupEnd { get; set; }

        [MustBeTrue(ErrorMessage = "Paketin son kullanma tarihi geçmiş ürün içermediğini onaylamalısınız.")]
        [Display(Name = "Son kullanma tarihi geçmiş ürün içermez")]
        public bool ConfirmsNoExpiredItems { get; set; }

        /// <summary>Düzenlemede: şimdiye kadar rezerve edilmiş adet (adet bundan aşağı düşürülemez).</summary>
        public int ReservedCount { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
