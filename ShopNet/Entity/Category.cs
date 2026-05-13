using System.ComponentModel.DataAnnotations;

namespace ShopNet.Entity
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public string? Image { get; set; }

        public int? ParentId { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
