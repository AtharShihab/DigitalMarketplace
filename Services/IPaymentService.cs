using DigitalMarketplace.Models;
using Microsoft.AspNetCore.Http;

namespace DigitalMarketplace.Services
{
    public interface IPaymentService
    {
        // 1. Takes the purchase details and returns the URL to redirect the user to (the gateway's checkout page)
        Task<string> InitiatePaymentAsync(Purchase purchase, Product product, string buyerName, string buyerEmail, string baseUrl);

        // 2. Validates the response that comes back from the gateway after payment
        Task<bool> ValidatePaymentAsync(IFormCollection callbackData);
    }
}