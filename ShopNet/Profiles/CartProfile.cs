using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;
using System.Linq;

namespace ShopNet.Profiles
{
    public class CartProfile : Profile
    {
        public CartProfile()
        {
            CreateMap<Cart, CartResponseDto>()
                .ForMember(d => d.BuyerId, o => o.MapFrom(s => s.UserId.ToString()));

            CreateMap<CartItem, CartItemResponseDto>()
    .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
    .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
    .ForMember(dest => dest.DiscountPrice, opt => opt.MapFrom(src => src.Product.DiscountPrice))
    .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Product.Brand))
    .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom(src =>
        (src.Product.Images != null && src.Product.Images.Any())
        ? src.Product.Images.FirstOrDefault().ImageUrl
        : "assets/images/no-image.png"));

            CreateMap<CartUpdateDto, CartItem>();
        }
    }
}