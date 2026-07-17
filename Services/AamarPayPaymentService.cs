using System.Text;
using System.Text.Json;
using DigitalMarketplace.Models;
using DigitalMarketplace.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace DigitalMarketplace.Services
{
    public class AamarPayPaymentService : IPaymentService
    {
        private readonly AamarPaySettings _settings;
        private readonly HttpClient _httpClient;

        public AamarPayPaymentService(IOptions<AamarPaySettings> settings, HttpClient httpClient)
        {
            _settings = settings.Value;
            _httpClient = httpClient;
        }

        public async Task<string> InitiatePaymentAsync(Purchase pendingPurchase, string buyerName, string buyerEmail, string buyerPhone)
        {
            var payload = new
            {
                store_id = _settings.StoreId,
                signature_key = _settings.SignatureKey,
                tran_id = pendingPurchase.Id.ToString(),
                amount = pendingPurchase.PurchasePrice.ToString("0.00"),
                currency = "BDT",
                desc = $"Purchase for Product ID: {pendingPurchase.ProductId}",
                cus_name = buyerName,
                cus_email = buyerEmail,
                cus_phone = string.IsNullOrEmpty(buyerPhone) ? "01700000000" : buyerPhone,
                type = "json",
                success_url = _settings.SuccessUrl,
                fail_url = _settings.FailUrl,
                cancel_url = _settings.CancelUrl
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_settings.BaseUrl, jsonContent);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(responseString);
            if (jsonDoc.RootElement.TryGetProperty("payment_url", out var paymentUrlElement))
            {
                return paymentUrlElement.GetString() ?? throw new Exception("Payment URL was null.");
            }

            throw new Exception("Failed to retrieve payment URL from aamarPay.");
        }

        public Task<bool> ValidatePaymentAsync(string transactionId)
        {
            return Task.FromResult(true);
        }

        public (string TransactionId, bool IsSuccessful) ParseCallbackData(IFormCollection form)
        {
            var transactionId = form["mer_txnid"].ToString();
            var payStatus = form["pay_status"].ToString();
            bool isSuccessful = payStatus == "Successful";
            return (transactionId, isSuccessful);
        }
    }
}
