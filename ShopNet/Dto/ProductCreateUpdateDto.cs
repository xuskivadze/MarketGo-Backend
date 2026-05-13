namespace ShopNet.Dto
{
    public class ProductCreateUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }

        public int MinStockThreshold { get; set; } = 5;
        public int Stock { get; set; }
        public int CategoryId { get; set; }

        public List<ProductImageUpdateDto> Images { get; set; } = new();
        public decimal? DiscountPrice { get; set; }
        public DateTime? DiscountStartDate { get; set; }
        public DateTime? DiscountEndDate { get; set; }
    }
        public class ProductImageUpdateDto
       {
        public string ImageUrl { get; set; } = string.Empty;

       }
}
