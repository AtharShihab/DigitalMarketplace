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

        // GET: /products/edit/{id}
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            // Security: Ensure the logged-in user owns this product
            var userId = _userManager.GetUserId(User);
            if (product.SellerId != userId)
                return Forbid();

            return View(product);
        }

        // POST: /products/edit/{id}
        [Authorize(Roles = "Seller")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Product product, IFormFile? file)
        {
            // Tell the validator to ignore fields we handle manually
            ModelState.Remove("SellerId");
            ModelState.Remove("FileUrl");

            if (!ModelState.IsValid)
                return View(product);

            // Fetch the original to verify ownership
            var existingProduct = await _productService.GetProductByIdAsync(id);
            if (existingProduct == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (existingProduct.SellerId != userId)
                return Forbid();

            // Preserve the original SellerId and Id
            product.Id = id;
            product.SellerId = existingProduct.SellerId;
            product.CreatedDate = existingProduct.CreatedDate;
            product.FileUrl = existingProduct.FileUrl;

            // Handle file replacement
            if (file != null && file.Length > 0)
            {
                var fileUrl = await _fileService.UploadFileAsync(file);
                product.FileUrl = fileUrl;
            }

            await _productService.UpdateProductAsync(product);

            return RedirectToAction(nameof(Index));
        }

        // GET: /products/delete/{id}
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (product.SellerId != userId)
                return Forbid();

            return View(product);
        }

        // POST: /products/delete/{id}
        [Authorize(Roles = "Seller")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (product.SellerId != userId)
                return Forbid();

            await _productService.DeleteProductAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}