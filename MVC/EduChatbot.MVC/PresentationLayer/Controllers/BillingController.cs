using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ServiceLayer.Services;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = AuthConstants.Admin)]
    public class BillingController : Controller
    {
        private readonly IBillingService _billingService;

        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _billingService.GetPortalAsync());
        }

        public async Task<IActionResult> Pricing()
        {
            return View(await _billingService.GetPricingAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string planName)
        {
            var checkout = await _billingService.StartCheckoutAsync(planName);
            if (checkout == null)
                return RedirectToAction(nameof(Index));

            return RedirectToAction(nameof(Checkout), new { id = checkout.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int id)
        {
            var checkout = await _billingService.GetCheckoutAsync(id);
            return checkout == null ? NotFound() : View(checkout);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int id)
        {
            await _billingService.PayCheckoutAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel()
        {
            await _billingService.CancelSubscriptionAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
