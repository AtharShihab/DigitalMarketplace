using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DigitalMarketplace.Models;
using DigitalMarketplace.Services;

namespace DigitalMarketplace.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IPurchaseService _purchaseService;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(
            IPaymentService paymentService,
            IPurchaseService purchaseService,
            UserManager<IdentityUser> userManager)
        {
            _paymentService = paymentService;
            _purchaseService = purchaseService;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> InitiateCheckout(Guid productId)
        {
            var buyer = await _userManager.FindByNameAsync(User.Identity.Name);
            if (buyer == null) return Unauthorized();

            var pendingPurchase = await _purchaseService.CreatePendingPurchaseAsync(productId, buyer.Id);

            var paymentUrl = await _paymentService.InitiatePaymentAsync(
                pendingPurchase,
                buyer.UserName,
                buyer.Email,
                buyer.PhoneNumber
            );

            return Redirect(paymentUrl);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        [Route("/Success")]
        public async Task<IActionResult> Success([FromForm] IFormCollection form)
        {
            var (transactionId, isSuccessful) = _paymentService.ParseCallbackData(form);

            if (isSuccessful && !string.IsNullOrEmpty(transactionId))
            {
                await _purchaseService.MarkPurchaseCompletedAsync(transactionId);
                return View("PaymentSuccess");
            }

            return RedirectToAction("Fail");
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        [Route("/Fail")]
        public async Task<IActionResult> Fail([FromForm] IFormCollection form)
        {
            var (transactionId, _) = _paymentService.ParseCallbackData(form);

            if (!string.IsNullOrEmpty(transactionId))
            {
                await _purchaseService.MarkPurchaseFailedAsync(transactionId);
            }

            return View("PaymentFailed");
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        [Route("/Cancel")]
        public async Task<IActionResult> Cancel([FromForm] IFormCollection form)
        {
            var (transactionId, _) = _paymentService.ParseCallbackData(form);

            if (!string.IsNullOrEmpty(transactionId))
            {
                await _purchaseService.MarkPurchaseFailedAsync(transactionId);
            }

            return View("PaymentCancelled");
        }
    }
}
