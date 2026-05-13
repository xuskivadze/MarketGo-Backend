using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Repository;
using ShopNet.Services.Interface;

namespace ShopNet.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly IMapper _mapper;

        public UserService(IGenericRepository<User> userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllAsync();
            return _mapper.Map<IReadOnlyList<UserResponseDto>>(users);
        }
        public async Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> RegisterUserAsync(RegisterDto dto)
        {
            var user = _mapper.Map<User>(dto);
            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
            return _mapper.Map<UserResponseDto>(user);
        }
    }
}
