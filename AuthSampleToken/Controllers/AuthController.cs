using AuthSampleToken.Data;
using AuthSampleToken.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthSampleToken.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        private readonly string key;
        public AuthController(IConfiguration config, ApplicationDbContext context)
        {

            _config = config;
            _context = context;
            key = _config["Jwt:Key"];
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            var u = _context.Users.SingleOrDefault(x => x.Username == model.Username);
            if (u == null || !BCrypt.Net.BCrypt.Verify(model.Password, u.Password))
                return Unauthorized();

            var rt = Guid.NewGuid().ToString();

            u.RefreshToken = rt;
            u.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            _context.SaveChanges();

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, u.Username),
                new Claim(ClaimTypes.Role, u.Role),

            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256
                )
            );



            return Ok(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(token),
                refreshToken = rt,
                user = u,
            });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshRequest model)
        {
            var user = _context.Users.SingleOrDefault(u => u.RefreshToken == model.RefreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
            if (user == null) return Unauthorized();

            // tạo token mới
            var claims = new[] {
                new Claim(ClaimTypes.Name, user.Username)
            };

            var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256
            ));


            return Ok(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(token),
                user
            });

        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult GetAdminData()
        {
            return Ok("Chỉ admin mới xem được nội dung này.");
        }

        [Authorize(Roles = "User")]
        [HttpGet("user-only")]
        public IActionResult GetUserData()
        {
            return Ok("Chào người dùng!");
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetUserInfo()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var u = _context.Users.SingleOrDefault(x => x.Username == username);
            return Ok(new
            {
                username,
                role,
                user = u,
            });
        }
    }
}
