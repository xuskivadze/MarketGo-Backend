namespace ShopNet.Dto
{
    public class ProductReviewCreateDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string UserEmail { get; set; }
    }
}
