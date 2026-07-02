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
            // First, get the IDs of the products they successfully purchased
            var purchasedProductIds = await _context.Purchases
                .Where(p => p.BuyerId == userId && p.PaymentStatus == "Completed")
                .Select(p => p.ProductId)
                .ToListAsync();

            // Then, fetch the actual product details for those IDs
            return await _context.Products
                .Where(prod => purchasedProductIds.Contains(prod.Id))
                .ToListAsync();
        }
    }
}
