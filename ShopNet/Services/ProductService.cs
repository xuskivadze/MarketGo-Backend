using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using ShopNet.Page;
using ShopNet.Repository;
using System;

namespace ShopNet.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _repo;
        private readonly IMapper _mapper;

        public ProductService(IGenericRepository<Product> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ProductResponseDto> GetProductByIdAsync(int id)
        {
            var item = await _repo.Query()
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            return _mapper.Map<ProductResponseDto>(item);
        }

        public async Task<List<ProductResponseDto>> GetLowStockProductsAsync()
        {
            var lowStockItems = await _repo.Query()
                .Where(p => p.Stock <= p.MinStockThreshold)
                .ToListAsync();

            return _mapper.Map<List<ProductResponseDto>>(lowStockItems);
        }

        public async Task<ProductResponseDto> CreateProductAsync(ProductCreateUpdateDto dto)
        {
            if (dto.DiscountPrice.HasValue)
            {
                if (dto.DiscountPrice >= dto.Price)
                    throw new ArgumentException("Discount price must be lower than the regular price.");

                if (dto.DiscountStartDate >= dto.DiscountEndDate)
                    throw new ArgumentException("Discount start date must be before the end date.");
            }

            var item = _mapper.Map<Product>(dto);
            await _repo.AddAsync(item);
            await _repo.SaveChangesAsync();
            return _mapper.Map<ProductResponseDto>(item);
        }


      

        public async Task UpdateProductAsync(int id, ProductCreateUpdateDto dto)
        {
            var item = await _repo.Query()
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (item != null)
            {
                if (dto.DiscountPrice.HasValue)
                {
                    if (dto.DiscountPrice >= dto.Price)
                        throw new ArgumentException("Discount price must be lower than the regular price.");

                    if (dto.DiscountStartDate >= dto.DiscountEndDate)
                        throw new ArgumentException("Discount start date must be before the end date.");
                }

                if (item.Images != null)
                {
                    item.Images.Clear();
                }

                _mapper.Map(dto, item);
                _repo.Update(item);
                await _repo.SaveChangesAsync();
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item != null)
            {
                _repo.Delete(item);
                await _repo.SaveChangesAsync();
            }
        }


        public async Task<PagedResult<ProductResponseDto>> GetProductsAsync(
             int? categoryId = null,
             decimal? minPrice = null,
             decimal? maxPrice = null,
             string? search = null,
             string? sort = null,
             int pageIndex = 1,
             int pageSize = 10)
        {
            var query = _repo.Query()
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking();

            var now = DateTime.UtcNow;

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (minPrice.HasValue || maxPrice.HasValue)
            {
                query = query.Where(p =>
                    (p.DiscountPrice.HasValue && now >= p.DiscountStartDate && now <= p.DiscountEndDate
                        ? p.DiscountPrice.Value
                        : p.Price) >= (minPrice ?? 0) &&
                    (p.DiscountPrice.HasValue && now >= p.DiscountStartDate && now <= p.DiscountEndDate
                        ? p.DiscountPrice.Value
                        : p.Price) <= (maxPrice ?? decimal.MaxValue));
            }

            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchLower) ||
                                         p.Description.ToLower().Contains(searchLower));
            }

            var totalCount = await query.CountAsync();

            query = sort switch
            {
                "priceAsc" => query.OrderBy(p => p.DiscountPrice.HasValue && now >= p.DiscountStartDate && now <= p.DiscountEndDate ? p.DiscountPrice.Value : p.Price),
                "priceDesc" => query.OrderByDescending(p => p.DiscountPrice.HasValue && now >= p.DiscountStartDate && now <= p.DiscountEndDate ? p.DiscountPrice.Value : p.Price),
                "name" => query.OrderBy(p => p.Name),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ProductResponseDto>
            {
                Items = _mapper.Map<IReadOnlyList<ProductResponseDto>>(items),
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }


    }
}