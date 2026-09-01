using System.Threading.Tasks;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model.Authentication;
using GameCatalog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : Controller
{
    private readonly IAuthenticationService _authService;
    private readonly TokenService _tokenService;

    public AuthenticationController(IAuthenticationService authService, TokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginData model)
    {
        Player result = await _authService.Login(model);
        if (result == null)
            return BadRequest(new { message = "Error" });

        var token = _tokenService.CreateToken(result);

        return Ok(new
        {
            message = "Login successful",
            id = result.Id,
            token = token
        });

    }
}
