using Microsoft.AspNetCore.Mvc;
using CollegeJournal.API.Models;
using CollegeJournal.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeJournal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterRequest request)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                return BadRequest("Пользователь уже существует");

            var user = new Student
            {
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = UserRole.Student,
                Group = request.Group
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Регистрация успешна", UserId = user.Id });
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized("Неверные учетные данные");

            return Ok(new
            {
                Message = "Вход успешен",
                UserId = user.Id,
                Name = $"{user.FirstName} {user.LastName}",
                Role = user.Role
            });
        }

        private string HashPassword(string password)
            => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));

        private bool VerifyPassword(string password, string hash)
            => HashPassword(password) == hash;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
    }
}