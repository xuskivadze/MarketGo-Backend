using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;

namespace ShopNet.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order, OrderResponseDto>()
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.TotalAmount));

            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom(src =>
                    src.Product.Images != null && src.Product.Images.Any()
                    ? src.Product.Images.FirstOrDefault().ImageUrl
                    : "assets/images/no-image.png"));

            CreateMap<OrderCreateDto, Order>();
        }
    }
}