using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Testapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        public AuthController(IConfiguration config) => _config = config;

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto login)
        {
            if (login.Username == "manager" && login.Password == "password123")
            {
                var keyString = _config["Jwt:Key"]
                                ?? throw new InvalidOperationException("JWT Key missing");
                var key = Encoding.ASCII.GetBytes(keyString);

                var expireHoursString = _config["Jwt:ExpireHours"]
                                        ?? throw new InvalidOperationException("JWT ExpireHours missing");
                var expireHours = double.TryParse(expireHoursString, out var hours)
                    ? hours
                    : throw new InvalidOperationException("JWT ExpireHours invalid");

                var tokenHandler = new JwtSecurityTokenHandler();

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, login.Username),
                        new Claim(ClaimTypes.Role, "Manager") // MUST use ClaimTypes.Role
                    }),
                    Expires = DateTime.UtcNow.AddHours(expireHours),
                    Issuer = _config["Jwt:Issuer"]
                             ?? throw new InvalidOperationException("JWT Issuer missing"),
                    Audience = _config["Jwt:Audience"]
                             ?? throw new InvalidOperationException("JWT Audience missing"),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature
                    )
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return Ok(new { Token = tokenHandler.WriteToken(token) });
            }

            return Unauthorized("Invalid credentials");
        }
    }

    public class LoginDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
