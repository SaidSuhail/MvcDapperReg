using Microsoft.AspNetCore.Mvc;
using MvcDapperReg.DTOs;
using MvcDapperReg.Service;

namespace MvcDapperReg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController:ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]UserDto.RegisterDto dto)
        {
            var result = await _userService.RegisterUserAsync(dto);
            return Ok(new { message = result });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserDto.LoginDto dto)
        {
            var user = await _userService.LoginUserAsync(dto);
            return Ok(user);
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }
    }
}
