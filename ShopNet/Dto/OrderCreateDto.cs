namespace ShopNet.Dto
{
    public class OrderCreateDto
    {
        public string BasketId { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
    }
}
