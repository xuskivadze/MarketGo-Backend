using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponseDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
            .ForMember(d => d.PictureUrl, o => o.MapFrom(s =>
                s.Images != null && s.Images.Any() ? s.Images.First().ImageUrl : null))
            .ForMember(d => d.Images, o => o.MapFrom(s => s.Images))
            .ForMember(d => d.CurrentPrice, o => o.MapFrom(s =>
                (s.DiscountPrice.HasValue &&
                 s.DiscountStartDate <= DateTime.UtcNow &&
                 s.DiscountEndDate >= DateTime.UtcNow)
                ? s.DiscountPrice.Value
                : s.Price))
            .ForMember(d => d.AverageRating, o => o.MapFrom(s =>
                s.Reviews != null && s.Reviews.Any() ? s.Reviews.Average(r => r.Rating) : 0))
            .ForMember(d => d.ReviewCount, o => o.MapFrom(s =>
                s.Reviews != null ? s.Reviews.Count : 0));

        CreateMap<ProductImage, ProductImageDto>();

        CreateMap<ProductUpdateDto, Product>();

        CreateMap<ProductCreateUpdateDto, Product>()
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));

        CreateMap<ProductImageUpdateDto, ProductImage>();
    }
}