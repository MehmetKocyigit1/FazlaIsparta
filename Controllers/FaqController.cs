using FazlaISPARTA.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FazlaISPARTA.Controllers
{
    public class FaqController : Controller
    {
        private readonly IFaqService _faq;

        public FaqController(IFaqService faq)
        {
            _faq = faq;
        }

        public async Task<IActionResult> Index() => View(await _faq.GetActiveAsync());
    }
}
