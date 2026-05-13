using System.Collections.Generic;

namespace ShopNet.Dto
{
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal CurrentPrice { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();
    }
}