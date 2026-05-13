using Microsoft.EntityFrameworkCore;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using ShopNet.Repository;

namespace ShopNet.Services
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly JwtService _jwt;

        public AuthService(IGenericRepository<User> userRepo, JwtService jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userRepo.Query()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existing != null)
            {
                return false;
            }

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                City = dto.City
            };

            await _userRepo.AddAsync(user);

            await _userRepo.SaveChangesAsync();

            return true;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepo.Query()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null) return null;

            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok) return null;

            return _jwt.GenerateToken(user);
        }
    }
}