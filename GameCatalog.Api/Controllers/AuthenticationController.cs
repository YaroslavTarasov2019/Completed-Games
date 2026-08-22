using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model.Authentication;

namespace GameCatalog.Api.Controllers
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
        public IActionResult Login([FromBody] UserLoginData model)
        {
            var result = _authService.Login(model);
            if (result == null)
                return BadRequest(new { message = "Error" });

            return Ok(new { message = "OK", id = result });
        }
    }
}
