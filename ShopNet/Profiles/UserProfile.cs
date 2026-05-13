using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;

namespace ShopNet.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            CreateMap<RegisterDto, User>();
        }
    }
}
