using ShopNet.Entity;

public class ProductReview
{
    public int Id { get; set; }
    public int Rating { get; set; } 
    public string Comment { get; set; }
    public string UserEmail { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product? Product { get; set; }
}