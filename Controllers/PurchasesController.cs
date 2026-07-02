using DigitalMarketplace.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DigitalMarketplace.Controllers
{
    [Authorize] // Only logged-in users can access this controller
    public class PurchasesController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IProductService _productService;
        private readonly UserManager<IdentityUser> _userManager;

        public PurchasesController(
            IPurchaseService purchaseService, 
            IProductService productService,
            UserManager<IdentityUser> userManager)
        {
            _purchaseService = purchaseService;
            _productService = productService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated.");
            }

            var purchases = await _purchaseService.GetUserPurchasesAsync(userId);
            return View(purchases);
        }

        [HttpGet]
        public IActionResult Viewer(Guid id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ViewPdf(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated.");
            }

            // 1. Check if the user actually bought this item and payment is complete
            var hasPurchased = await _purchaseService.HasUserPurchasedProductAsync(userId, id);
            
            if (!hasPurchased)
            {
                return Unauthorized("You must purchase this product to view it.");
            }

            // 2. Fetch the product details to get the file path
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null || string.IsNullOrEmpty(product.FileUrl))
            {
                return NotFound("File not found.");
            }

            // 3. Construct the secure local path (assuming LocalFileService for MVP)
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.FileUrl.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Physical file is missing from the server.");
            }

            // 4. Stream the file securely. 
            // Notice we DO NOT provide a file download name. This tells the browser to display it inline if possible.
            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(fileStream, "application/pdf");
        }
    }
}
