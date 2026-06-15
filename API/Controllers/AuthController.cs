using Microsoft.AspNetCore.Mvc;
using Infrastructure.Data;
using Domain.Entities;

namespace API.Controllers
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
        public IActionResult Register(RegisterDto dto)
        {
            if(_context.Users.Any(x => x.Email == dto.Email))
            {
                return BadRequest("Email already exists.");
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHelper.Hash(dto.Password),
                Role = "Company"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var hash = PasswordHelper.Hash(dto.Password);

            var user = _context.Users.FirstOrDefault( x => 
            x.Email == dto.Email && x.PasswordHash == hash);

            if (user == null)
            {
                return Unauthorized();
            }

            return Ok("Login successful");
        }
    }
}