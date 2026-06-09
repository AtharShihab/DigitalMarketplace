using DigitalMarketplace.Models;

namespace DigitalMarketplace.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task CreateProductAsync(Product product);
    }
}