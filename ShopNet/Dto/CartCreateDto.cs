namespace ShopNet.Dto
{
    public class CartCreateDto
    {
        public string Id { get; set; }
        public List<CartUpdateDto> Items { get; set; }
    }
}
