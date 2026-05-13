using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using ShopNet.Repository;

namespace ShopNet.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repo;
        private readonly IMapper _mapper;
        public CategoryService(IGenericRepository<Category> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<CategoryResponseDto>> GetCategoriesAsync()
        {
            var items = await _repo.GetAllAsync();
            return _mapper.Map<IReadOnlyList<CategoryResponseDto>>(items);
        }
        public async Task<CategoryResponseDto> GetCategoryByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return _mapper.Map<CategoryResponseDto>(item);
        }
        public async Task<CategoryResponseDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            var item = _mapper.Map<Category>(dto);
            await _repo.AddAsync(item);
            await _repo.SaveChangesAsync();
            return _mapper.Map<CategoryResponseDto>(item);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);

            if (category == null) return false;

            _repo.Delete(category);
            return await _repo.SaveChangesAsync();
        }
    }
}