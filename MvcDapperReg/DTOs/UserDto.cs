namespace MvcDapperReg.DTOs
{
    public class UserDto
    {
        public class RegisterDto
        {
            public string? UserName { get; set; }
            public string? Email { get; set; }
            public string? Password { get; set; }
        }
        public class LoginDto
        {
            public string? Email { get; set; }
            public string? Password { get; set; }
        }
        public class UserViewDto
        {
            public int Id { get; set; }
            public string? UserName { get; set; }
            public string? Email { get; set; }
        }
        public class AuthResponseDto
        { 
            public int UserId { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string AccessToken { get; set; }
            public string RefreshToken { get; set; }
           
        }
    }
}
