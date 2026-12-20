using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FazlaISPARTA.TagHelpers
{
    /// <summary>
    /// Custom Tag Helper: &lt;stock-badge remaining="@Model.RemainingQuantity"&gt;&lt;/stock-badge&gt;
    /// Kalan adede göre: 0 → "Tükendi", 1–3 → "Son X paket!", diğer → "X paket".
    /// Ekstra CSS sınıfı vermek için class="..." yazılabilir; mevcut sınıflarla birleştirilir.
    /// </summary>
    [HtmlTargetElement("stock-badge", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class StockBadgeTagHelper : TagHelper
    {
        public const int LowStockThreshold = 3;

        [HtmlAttributeName("remaining")]
        public int Remaining { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            string text, css;
            if (Remaining <= 0)
            {
                text = "Tükendi";
                css = "fi-stock fi-stock-out";
            }
            else if (Remaining <= LowStockThreshold)
            {
                text = $"Son {Remaining} paket!";
                css = "fi-stock fi-stock-low";
            }
            else
            {
                text = $"{Remaining} paket";
                css = "fi-stock";
            }

            var existing = output.Attributes["class"]?.Value?.ToString();
            output.Attributes.SetAttribute("class", string.IsNullOrEmpty(existing) ? css : $"{existing} {css}");
            output.Attributes.SetAttribute("data-remaining", Remaining);
            output.Content.SetContent(text);
        }
    }
}
