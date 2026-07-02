using DigitalMarketplace.Data;
using DigitalMarketplace.Models;
using DigitalMarketplace.Services;
using Microsoft.EntityFrameworkCore;

namespace DigitalMarketplace.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            // fetch all products order by newest product first
            return await _context.Products.OrderByDescending(p => p.CreatedDate).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreateProductAsync(Product product)
        {
            product.Id = Guid.NewGuid();
            product.CreatedDate = DateTime.UtcNow;
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

    }
}