using MvcDapperReg.DTOs;
using MvcDapperReg.Models;

namespace MvcDapperReg.Service
{
    public interface IUserService
    {
        Task<string> RegisterUserAsync(UserDto.RegisterDto dto);
        Task<UserDto.AuthResponseDto> LoginUserAsync(UserDto.LoginDto dto);
        Task<IEnumerable<UserDto.UserViewDto>> GetAllUsersAsync();
    }
}
