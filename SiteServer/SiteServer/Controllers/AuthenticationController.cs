using Microsoft.AspNetCore.Mvc;
using SiteServer.Interfaces.Services;
using SiteServer.Model.Authentication;

namespace SiteServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : Controller
    {
        private readonly IAuthenticationService _authService;

        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginData model)
        {
            var result = await _authService.LoginAsync(model);
            if (result == null)
                return BadRequest(new { message = "Error" });

            return Ok(new { message = "OK", id = result });
        }
    }
}
