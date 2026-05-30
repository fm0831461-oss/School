using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using school.DTOs.Auth;
using school.Models;
using school.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
namespace school.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Phone) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Phone and Password are required");
            }

            var phone = dto.Phone.Trim();
            var password = dto.Password.Trim();

            var user = await _db.Teachers
                .FirstOrDefaultAsync(x => x.Phone != null && x.Phone.Trim() == phone);

            if (user == null)
                 return Unauthorized("Invalid Phone");

            if (user.Password.Trim() != password)
                return Unauthorized("Invalid password");

            var token = GenerateToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    user.TeacherId,
                    user.TeacherName,
                    user.Phone
                }
            });
        }

        private string GenerateToken(Teacher user)
        {
            var jwt = _config.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"])
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.TeacherId.ToString()),
                new Claim(ClaimTypes.Name, user.TeacherName ?? ""),
                new Claim(ClaimTypes.Role, "Teacher")
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //////////////////////////////////////





// [HttpPost("register-teacher")]
// public IActionResult Test()
// {
//     return Ok("API WORKING");
// }




// [HttpPost("register-teacher")]
// public async Task<IActionResult> RegisterTeacher([FromBody] RegisterDto dto)
// {
//     var exists = await _db.Teachers
//         .AnyAsync(x => x.Email == dto.Email);

//     if (exists)
//         return BadRequest("Email already exists");

//     var teacher = new Teacher
//     {
//         TeacherName = dto.Name,
//         Email = dto.Email,
//         Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
//         Phone = dto.Phone
//     };

//     _db.Teachers.Add(teacher);
//     await _db.SaveChangesAsync();

//     return Ok("Teacher registered successfully");
// }


    }
}