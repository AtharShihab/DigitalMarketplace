using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace DigitalMarketplace.Models{
    public class Product{
        [Key]
        public Guid Id { get; set; }
        public string SellerId { get; set; }
        [ForeignKey(nameof(SellerId))]
        public IdentityUser? Seller { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be at least $0.01.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
    
}
