using ShopNet.Dto;
using ShopNet.Page;
namespace ShopNet.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto> GetProductByIdAsync(int id);
        Task<ProductResponseDto> CreateProductAsync(ProductCreateUpdateDto dto);
        Task UpdateProductAsync(int id, ProductCreateUpdateDto dto);
        Task DeleteProductAsync(int id);
        Task<List<ProductResponseDto>> GetLowStockProductsAsync();
        Task<PagedResult<ProductResponseDto>> GetProductsAsync(
          int? categoryId = null,
          decimal? minPrice = null,
          decimal? maxPrice = null,
          string? search = null,
          string? sort = null,
          int pageIndex = 1,
          int pageSize = 10
      );
    }
}