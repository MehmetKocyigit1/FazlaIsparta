using System.Globalization;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FazlaISPARTA.TagHelpers
{
    /// <summary>
    /// Custom Tag Helper: &lt;countdown end-utc="@Model.PickupEndUtc"&gt;&lt;/countdown&gt;
    /// Razor bu etiketi gördüğünde Process metodu çalışır ve onu &lt;span data-end="..."&gt; etiketine dönüştürür.
    /// Kalan süreyi sunucu da hesaplayıp ilk değeri yazar (JavaScript kapalı olsa bile anlamlı bir metin görünür);
    /// wwwroot/js/countdown.js her saniye data-end'e bakarak "02:14:05 kaldı" metnini günceller.
    /// </summary>
    [HtmlTargetElement("countdown", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class CountdownTagHelper : TagHelper
    {
        /// <summary>Geri sayımın biteceği an (UTC).</summary>
        [HtmlAttributeName("end-utc")]
        public DateTime EndUtc { get; set; }

        /// <summary>Süre dolunca gösterilecek metin.</summary>
        [HtmlAttributeName("expired-text")]
        public string ExpiredText { get; set; } = "Süre doldu";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var endUtc = DateTime.SpecifyKind(EndUtc, DateTimeKind.Utc);

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "fi-countdown");
            // ISO 8601 + "Z": JavaScript'in new Date() ile doğru (UTC) okuyabileceği biçim.
            output.Attributes.SetAttribute("data-end", endUtc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
            output.Attributes.SetAttribute("data-expired-text", ExpiredText);

            var remaining = endUtc - DateTime.UtcNow;
            output.Content.SetContent(remaining <= TimeSpan.Zero
                ? ExpiredText
                : $"{(int)remaining.TotalHours:00}:{remaining.Minutes:00}:{remaining.Seconds:00} kaldı");
        }
    }
}
