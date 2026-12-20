using System.ComponentModel.DataAnnotations;
using FazlaISPARTA.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.ViewModels.Packages
{
    /// <summary>/Packages sayfasının filtreleri (query string'den bağlanır) ve sonuçları.</summary>
    public class PackageFilterViewModel
    {
        public const int PageSize = 9;

        [Display(Name = "Kategori")]
        public string? Category { get; set; }

        [Display(Name = "İlçe")]
        public string? District { get; set; }

        [Display(Name = "En fazla fiyat")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir fiyat girin.")]
        public decimal? MaxPrice { get; set; }

        /// <summary>newest | cheapest | discount</summary>
        [Display(Name = "Sırala")]
        public string Sort { get; set; } = "newest";

        /// <summary>Sadece öğrenci fırsatı olan paketler (öğrenci fiyatı, öğrenciye özel ya da öğrenciye ekstra).</summary>
        [Display(Name = "Öğrenci fırsatları")]
        public bool Student { get; set; }

        public int Page { get; set; } = 1;

        // Sonuçlar ve açılır listeler (controller doldurur)
        public PagedResult<PackageCardViewModel> Result { get; set; } = new();
        public List<SelectListItem> Districts { get; set; } = new();
        public List<SelectListItem> SortOptions { get; set; } = new()
        {
            new SelectListItem("En yeni", "newest"),
            new SelectListItem("En ucuz", "cheapest"),
            new SelectListItem("En çok indirim", "discount")
        };
    }
}
