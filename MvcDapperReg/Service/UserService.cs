using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MvcDapperReg.DTOs;
using MvcDapperReg.Models;
using MvcDapperReg.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

namespace MvcDapperReg.Service
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }
        public async Task<string> RegisterUserAsync(UserDto.RegisterDto dto)
        {
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                UserName = dto.UserName!,
                Email = dto.Email!,
                Password = hashedPassword
            };
            return await _userRepository.RegisterUserAsync(user);
        }
        public async Task<UserDto.AuthResponseDto> LoginUserAsync(UserDto.LoginDto dto)
        {
            var user = await _userRepository.LoginUserAsync(dto.Email);
            if(user == null || !BCrypt.Net.BCrypt.Verify(dto.Password!, user.Password!))
           
             throw new Exception("Invalid Email Or Password");

            int accessMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationInMinutes"]!);
            int refreshDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"]!);

            var accessToken = GenerateToken(user, accessMinutes);
            var refreshToken = GenerateToken(user, refreshDays * 24 * 60);

            return new UserDto.AuthResponseDto
            {
                UserId = user.Id,
                Name = user.UserName,
                Email = user.Email,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
        public string GenerateToken(User user,int expiryMinutue)
        {
            var claims = new[]
            {
                 new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                 new Claim(ClaimTypes.Name, user.UserName),
                 new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutue),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
        public async Task<IEnumerable<UserDto.UserViewDto>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }
    }
 }