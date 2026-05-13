namespace ShopNet.Dto
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string BuyerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public List<OrderItemResponseDto> OrderItems { get; set; }
    }

   
}
