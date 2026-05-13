using ShopNet.Dto;

namespace ShopNet.Services.Interface
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto> GetUserByIdAsync(int id);
        Task<UserResponseDto> RegisterUserAsync(RegisterDto dto);
    }
}
