using DigitalMarketplace.Models;
using DigitalMarketplace.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketplace.Controllers
{

    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IFileService _fileService;

        public ProductsController(
            IProductService productService,
            UserManager<IdentityUser> userManager,
            IFileService fileService)
        {
            _productService = productService;
            _userManager = userManager;
            _fileService = fileService;
        }

        // GET: /products
        // anyone can view the catelog buyer, seller and unauthenticated guests
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        // GET: /products/create
        // only logged in user with "Seller" role can create products
        [Authorize(Roles = "Seller")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /products/create
        [Authorize(Roles = "Seller")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile file)
        {
            // Tell the validator to ignore SellerId since we will set it ourselves
            ModelState.Remove("SellerId");
            ModelState.Remove("FileUrl");

            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                product.SellerId = userId!;

                // Handle the File Upload using our Factory-injected service
                if (file != null && file.Length > 0)
                {
                    var fileUrl = await _fileService.UploadFileAsync(file);
                    product.FileUrl = fileUrl;
                }

                // Save to Database
                await _productService.CreateProductAsync(product);

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }
    }
}