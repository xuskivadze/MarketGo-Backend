namespace ShopNet.Dto
{
    public class CartResponseDto
    {
        public int Id { get; set; }
        public string BuyerId { get; set; }
        public List<CartItemResponseDto> Items { get; set; } = new();
    }

    public class CartItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Quantity { get; set; }
        public string PictureUrl { get; set; }
        public string Brand { get; set; }
    }
}