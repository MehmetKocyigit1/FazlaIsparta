using System.Globalization;
using FazlaISPARTA.Models.Enums;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FazlaISPARTA.Helpers
{
    /// <summary>
    /// Custom Html Helper'lar. IHtmlHelper için extension metot yazarak View'larda @Html.PriceTag(...) şeklinde kullanılırlar.
    /// TagBuilder ile HTML üretilir; içerik otomatik olarak HTML-encode edildiği için güvenlidir. IHtmlContent döndükleri için
    /// Razor çıktıyı tekrar encode etmez.
    /// </summary>
    public static class HtmlHelperExtensions
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        public static string FormatPrice(decimal value) =>
            value % 1 == 0 ? $"₺{value.ToString("N0", Tr)}" : $"₺{value.ToString("N2", Tr)}";

        /// <summary>
        /// Üstü çizili eski fiyat, yeni fiyat ve "%60 indirim" rozeti.
        /// Kullanım: @Html.PriceTag(Model.OriginalPrice, Model.DiscountedPrice)
        /// </summary>
        public static IHtmlContent PriceTag(this IHtmlHelper html, decimal original, decimal discounted, bool showBadge = true)
        {
            var wrapper = new TagBuilder("div");
            wrapper.AddCssClass("fi-price");

            var oldPrice = new TagBuilder("div");
            oldPrice.AddCssClass("fi-price-old");
            oldPrice.Attributes["aria-label"] = $"Normal fiyat {FormatPrice(original)}";
            oldPrice.InnerHtml.Append(FormatPrice(original));

            var newPrice = new TagBuilder("div");
            newPrice.AddCssClass("fi-price-new");
            newPrice.InnerHtml.Append(FormatPrice(discounted));

            wrapper.InnerHtml.AppendHtml(oldPrice);
            wrapper.InnerHtml.AppendHtml(newPrice);

            if (showBadge && original > 0)
            {
                var percent = (int)Math.Round((1 - discounted / original) * 100);
                var badge = new TagBuilder("span");
                badge.AddCssClass("fi-price-badge");
                badge.InnerHtml.Append($"%{percent} indirim");
                wrapper.InnerHtml.AppendHtml(badge);
            }

            return wrapper;
        }

        /// <summary>
        /// Rezervasyon durumuna göre renkli Bootstrap rozeti.
        /// Kullanım: @Html.StatusBadge(item.Status)
        /// </summary>
        public static IHtmlContent StatusBadge(this IHtmlHelper html, ReservationStatus status)
        {
            var (text, css, icon) = status switch
            {
                ReservationStatus.Pending => ("Teslim bekliyor", "text-bg-warning", "bi-hourglass-split"),
                ReservationStatus.Completed => ("Teslim edildi", "text-bg-success", "bi-check-circle"),
                ReservationStatus.Cancelled => ("İptal edildi", "text-bg-secondary", "bi-x-circle"),
                ReservationStatus.NoShow => ("Gelinmedi", "text-bg-danger", "bi-exclamation-triangle"),
                _ => (status.ToString(), "text-bg-light", "bi-circle")
            };

            var badge = new TagBuilder("span");
            badge.AddCssClass("badge rounded-pill fi-status-badge");
            badge.AddCssClass(css);

            var i = new TagBuilder("i");
            i.AddCssClass("bi " + icon + " me-1");
            i.Attributes["aria-hidden"] = "true";

            badge.InnerHtml.AppendHtml(i);
            badge.InnerHtml.Append(text);
            return badge;
        }

        /// <summary>1–5 arası puanı yıldızlarla gösterir. Kullanım: @Html.StarRating(4.5)</summary>
        public static IHtmlContent StarRating(this IHtmlHelper html, double? rating)
        {
            var span = new TagBuilder("span");
            span.AddCssClass("fi-stars");
            if (rating == null)
            {
                span.InnerHtml.Append("Henüz puan yok");
                return span;
            }

            span.Attributes["aria-label"] = $"5 üzerinden {rating.Value.ToString("0.0", Tr)} puan";
            for (int i = 1; i <= 5; i++)
            {
                var star = new TagBuilder("i");
                star.Attributes["aria-hidden"] = "true";
                star.AddCssClass(rating >= i ? "bi bi-star-fill" : rating >= i - 0.5 ? "bi bi-star-half" : "bi bi-star");
                span.InnerHtml.AppendHtml(star);
            }
            var value = new TagBuilder("span");
            value.AddCssClass("ms-1 fw-semibold");
            value.InnerHtml.Append(rating.Value.ToString("0.0", Tr));
            span.InnerHtml.AppendHtml(value);
            return span;
        }
    }
}
