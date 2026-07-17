using DigitalMarketplace.Data;
using DigitalMarketplace.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DigitalMarketplace.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly ApplicationDbContext _context;

        public PurchaseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasUserPurchasedProductAsync(string userId, Guid productId)
        {
            return await _context.Purchases
                .AnyAsync(p => p.BuyerId == userId
                            && p.ProductId == productId
                            && p.PaymentStatus == "Completed");
        }

        public async Task<IEnumerable<Product>> GetUserPurchasesAsync(string userId)
        {
            var purchasedProductIds = await _context.Purchases
                .Where(p => p.BuyerId == userId && p.PaymentStatus == "Completed")
                .Select(p => p.ProductId)
                .ToListAsync();

            return await _context.Products
                .Where(prod => purchasedProductIds.Contains(prod.Id))
                .ToListAsync();
        }

        public async Task<Purchase> CreatePendingPurchaseAsync(Guid productId, string buyerId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) throw new KeyNotFoundException("Product not found.");

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                BuyerId = buyerId,
                PurchaseDate = DateTime.UtcNow,
                PurchasePrice = product.Price,
                PaymentStatus = "Pending"
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
            return purchase;
        }

        public async Task MarkPurchaseCompletedAsync(string transactionId)
        {
            if (Guid.TryParse(transactionId, out var id))
            {
                var purchase = await _context.Purchases.FindAsync(id);
                if (purchase != null)
                {
                    purchase.PaymentStatus = "Completed";
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task MarkPurchaseFailedAsync(string transactionId)
        {
            if (Guid.TryParse(transactionId, out var id))
            {
                var purchase = await _context.Purchases.FindAsync(id);
                if (purchase != null)
                {
                    purchase.PaymentStatus = "Failed";
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
