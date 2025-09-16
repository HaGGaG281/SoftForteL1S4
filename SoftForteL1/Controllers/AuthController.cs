using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SoftForteL1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        private static List<User> users = new List<User>
        {
            new User { Id = 1, Username = "ahmed", Email = "haggag@gmail.com" , Password = "12345", Role = "Admin" },
            new User { Id = 2, Username = "mohamed", Email = "mohamed@gmail.com" , Password = "12345", Role = "Customer" },
        };

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDTO login)
        {
            var user = users.FirstOrDefault(x => x.Username == login.Username && x.Password == login.Password);
            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }

            //var jwtService = new JwtService();
            //var token = jwtService.GenerateToken(user);

            var token = _jwtService.GenerateToken(user);

            return Ok(new {Token = token});
        }

    }
}
