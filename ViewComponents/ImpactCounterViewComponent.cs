using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.ViewComponents
{
    /// <summary>Sitenin toplam etkisi: kurtarılan paket, toplam tasarruf, tahmini kurtarılan gıda (kg).</summary>
    public class ImpactCounterViewComponent : ViewComponent
    {
        private readonly IImpactService _impact;

        public ImpactCounterViewComponent(IImpactService impact)
        {
            _impact = impact;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _impact.GetSiteStatsAsync());
        }
    }
}
