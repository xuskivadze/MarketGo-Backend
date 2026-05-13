using ShopNet.Dto;
namespace ShopNet.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponseDto>> GetCategoriesAsync();
        Task<CategoryResponseDto> GetCategoryByIdAsync(int id);
        Task<CategoryResponseDto> CreateCategoryAsync(CategoryCreateDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}