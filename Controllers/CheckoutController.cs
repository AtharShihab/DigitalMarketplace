using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DigitalMarketplace.Models;
using DigitalMarketplace.Services;
using DigitalMarketplace.Data;

namespace DigitalMarketplace.Controllers
{
    [Authorize] // You must be logged in to buy something
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(ApplicationDbContext context, IPaymentService paymentService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _paymentService = paymentService;
            _userManager = userManager;
        }

        // 1. INITIATE THE BUY
        [HttpPost]
        public async Task<IActionResult> Buy(Guid productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();
            if (product.Price <= 0) return BadRequest("Invalid Price");

            var user = await _userManager.GetUserAsync(User);

            // Create a Pending Purchase Record
            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                BuyerId = user!.Id,
                PurchaseDate = DateTime.UtcNow,
                PurchasePrice = product.Price,
                PaymentStatus = "Pending" // Crucial! They haven't paid yet.
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            // Get the base URL of your local server (e.g., https://localhost:5001)
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            // Ask the Payment Service where to redirect the user
            var gatewayUrl = await _paymentService.InitiatePaymentAsync(purchase, product, user.UserName!, user.Email!, baseUrl);

            return Redirect(gatewayUrl);
        }

        // 2. THE FAKE GATEWAY PAGE (Only used for Path A Mocking)
        [AllowAnonymous]
        public IActionResult MockGateway(Guid transactionId, decimal amount, string productName)
        {
            ViewBag.TransactionId = transactionId;
            ViewBag.Amount = amount;
            ViewBag.ProductName = productName;
            return View();
        }

        // 3. THE CALLBACK (Webhook)
        [HttpPost]
        [AllowAnonymous] // Gateways are unauthenticated servers, they must be able to hit this!
        public async Task<IActionResult> Callback(IFormCollection form)
        {
            var transactionId = Guid.Parse(form["transactionId"]!);
            var purchase = await _context.Purchases.FindAsync(transactionId);
            
            if (purchase == null) return NotFound();

            // Validate the payment using our service
            var isValid = await _paymentService.ValidatePaymentAsync(form);

            if (isValid)
            {
                purchase.PaymentStatus = "Completed";
                await _context.SaveChangesAsync();
                
                // Redirect to a success page where they can download their file
                return Content("Payment Successful! In the next step, we will build the download page.");
            }

            purchase.PaymentStatus = "Failed";
            await _context.SaveChangesAsync();
            return Content("Payment Failed.");
        }
    }
}
