using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OrcoreWebAPI.Models;
using OrcoreWebAPI.Services;

namespace OrcoreWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public Task<LoginResponse> Login([FromBody] LoginRequest request)
        {
            return _authService.Login(request, HttpContext);
        }

        [HttpDelete("logout")]
        public Task<string> Logout()
        {
            return _authService.Logout(HttpContext);
        }
    }
}
