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
        Task<Purchase> CreatePendingPurchaseAsync(Guid productId, string buyerId);
        Task MarkPurchaseCompletedAsync(string transactionId);
        Task MarkPurchaseFailedAsync(string transactionId);
    }
}
