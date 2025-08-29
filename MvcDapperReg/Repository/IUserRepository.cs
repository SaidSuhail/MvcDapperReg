using MvcDapperReg.DTOs;
using MvcDapperReg.Models;

namespace MvcDapperReg.Repository
{
    public interface IUserRepository
    {
        Task<string> RegisterUserAsync(User user);
        Task<User> LoginUserAsync(string email);
        Task<IEnumerable<UserDto.UserViewDto>> GetAllUsersAsync();
    }
}
