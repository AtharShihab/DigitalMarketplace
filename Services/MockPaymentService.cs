using DigitalMarketplace.Models;
using Microsoft.AspNetCore.Http;

namespace DigitalMarketplace.Services
{
    public class MockPaymentService : IPaymentService
    {
        public Task<string> InitiatePaymentAsync(Purchase purchase, Product product, string buyerName, string buyerEmail, string baseUrl)
        {
            // Instead of asking a bank for a URL, we generate a link to our own fake gateway
            var mockGatewayUrl = $"{baseUrl}/Checkout/MockGateway?transactionId={purchase.Id}&amount={product.Price}&productName={Uri.EscapeDataString(product.Title)}";
            
            return Task.FromResult(mockGatewayUrl);
        }

        public Task<bool> ValidatePaymentAsync(IFormCollection callbackData)
        {
            // A real gateway sends a cryptographic signature. 
            // Our mock just checks if the fake form submitted a "SUCCESS" status.
            var status = callbackData["status"];
            return Task.FromResult(status == "SUCCESS");
        }
    }
}
