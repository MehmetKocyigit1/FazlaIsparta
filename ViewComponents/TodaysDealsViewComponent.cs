using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.ViewComponents
{
    /// <summary>Ana sayfada bugünün aktif paketlerini kart olarak gösterir.</summary>
    public class TodaysDealsViewComponent : ViewComponent
    {
        private readonly IPackageService _packages;

        public TodaysDealsViewComponent(IPackageService packages)
        {
            _packages = packages;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 6)
        {
            var deals = await _packages.GetTodaysDealsAsync(count);
            return View(deals);
        }
    }
}
