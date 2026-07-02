using DigitalMarketplace.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DigitalMarketplace.Services
{
    public interface IPurchaseService
    {
        Task<bool> HasUserPurchasedProductAsync(string userId, Guid productId);
        Task<IEnumerable<Product>> GetUserPurchasesAsync(string userId);
    }
}
