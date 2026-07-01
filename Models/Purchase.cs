using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace DigitalMarketplace.Models{
    public class Purchase{
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string BuyerId { get; set; } = string.Empty;
        [ForeignKey(nameof(BuyerId))]
        public IdentityUser? Buyer { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }
        public decimal PricePaid { get; set; }

        // This will be important later when we integrate Stripe
        public string StripeSessionId { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = "Pending";

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    }
}