using Microsoft.AspNetCore.Mvc;
using MvcDapperReg.DTOs;
using MvcDapperReg.Service;

namespace MvcDapperReg.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /Users/Index (All users)
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        // GET: /Users/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Users/Register
        [HttpPost]
        public async Task<IActionResult> Register(UserDto.RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _userService.RegisterUserAsync(dto);
            TempData["Message"] = result;
            return RedirectToAction("Login");
        }

        // GET: /Users/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Users/Login
        [HttpPost]
        public async Task<IActionResult> Login(UserDto.LoginDto dto)
        {
            try
            {
                var user = await _userService.LoginUserAsync(dto);
                TempData["Welcome"] = $"Welcome, {user.Name}";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(dto);
            }
        }
    }
}
