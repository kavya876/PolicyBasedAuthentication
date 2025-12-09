using Interfaces.IManagers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using System.Data;
using System.Security.Claims;

namespace PolicyBasedAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;
        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register register)
        {
            var result = await _authManager.Register(register);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            var result = await _authManager.LoginAsync(login);

            if (!result.Success)
            {
                return Unauthorized(new { Success = false, Message = "Invalid login attempt" });
            }
            HttpContext.Session.SetString("UserEmail", login.Email);
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var claims = new List<Claim>{
                    new Claim(ClaimTypes.Name, login.Email),
        new Claim(ClaimTypes.Email, login.Email),
        new Claim("Age", "18")
                };
            foreach (var role in result.Data.Roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    principal,
    new AuthenticationProperties { IsPersistent = true }
);
            return Ok(new { result, userEmail });
        }
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromQuery] string userId, [FromQuery] string role)
        {
            var result = await _authManager.AssignRole(userId, role);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok("Logged out successfully");
        }

    }
}