using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OrdersAPI.Models.Request;
using OrdersAPI.Services.Contracts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public AuthController(IUserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }


        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            _userService.CreateUser(request.Username, request.Password);
            return Ok();

        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            // check for valid user using hardcoded credentials

            var user = _userService.Authenticate(request.Username, request.Password);
            if (user == null)
            {
                return Unauthorized();
            }

            //claims generation 

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, user.Role),

            };

            //generate the token

            string keyString = _configuration["Jwt:key"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            //return the token

            return Ok(new { Token = tokenString });
        }
    }
}
