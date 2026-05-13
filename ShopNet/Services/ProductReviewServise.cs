using ShopNet.Data;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ShopNet.Services
{
    public class ProductReviewService : IProductReviewService
    {
        private readonly AppDbContext _context; 

        public ProductReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductReview>> GetAllReviewsAsync()
        {
            return await _context.ProductReviews
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task AddReviewAsync(ProductReviewCreateDto dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                throw new ArgumentException("1-5.");

            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
            if (!productExists)
                throw new KeyNotFoundException("not");

            var review = new ProductReview
            {
                ProductId = dto.ProductId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                UserEmail = dto.UserEmail,
                CreatedAt = DateTime.UtcNow
            };

            await _context.ProductReviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(int reviewId)
        {
            var review = await _context.ProductReviews.FindAsync(reviewId);

            if (review == null)
                throw new KeyNotFoundException("No review found.");

            _context.ProductReviews.Remove(review);
            await _context.SaveChangesAsync();
        }
    }
}