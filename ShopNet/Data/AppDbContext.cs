using Microsoft.EntityFrameworkCore;
using ShopNet.Entity;

namespace ShopNet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Entity.User> Users { get; set; }
        public DbSet<Entity.Category> Categories { get; set; }
        public DbSet<Entity.Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Entity.Cart> Carts { get; set; }
        public DbSet<Entity.CartItem> CartItems { get; set; }
        public DbSet<Entity.Order> Orders { get; set; }
        public DbSet<Entity.OrderItem> OrderItems { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
