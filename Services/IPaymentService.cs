using DigitalMarketplace.Models;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace DigitalMarketplace.Services
{
    public interface IPaymentService
    {
        Task<string> InitiatePaymentAsync(Purchase pendingPurchase, string buyerName, string buyerEmail, string buyerPhone);
        Task<bool> ValidatePaymentAsync(string transactionId);
        (string TransactionId, bool IsSuccessful) ParseCallbackData(IFormCollection form);
    }
}
