using ShopNet.Dto;

namespace ShopNet.Interfaces
{
    public interface IProductReviewService
    {
        Task AddReviewAsync(ProductReviewCreateDto dto);
        Task<List<ProductReview>> GetAllReviewsAsync();
        Task DeleteReviewAsync(int reviewId);
    }
}