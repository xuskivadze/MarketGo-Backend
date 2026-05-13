using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopNet.Entity
{
    public enum ProductStatus { ACTIVE, INACTIVE }
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int Stock { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }

        [Column(TypeName = "datetime")] 
        public DateTime? DiscountStartDate { get; set; }

        [Column(TypeName = "datetime")] 
        public DateTime? DiscountEndDate { get; set; }
        public string Brand { get; set; } = string.Empty;

        public int MinStockThreshold { get; set; } = 5;

        public ProductStatus Status { get; set; } = ProductStatus.ACTIVE;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public List<ProductImage> Images { get; set; } = new List<ProductImage>();
        public List<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }

    public class ProductImage
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int ProductId { get; set; }

        public Product? Product { get; set; }
    }
}

