using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model.Authentication;
using GameCatalog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController(
    IAuthenticationService authService,
    TokenService tokenService
    ) : Controller
{

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginData model)
    {
        Console.WriteLine("[AUTH] Login started");

        Player? result = await authService.Login(model);

        Console.WriteLine("[AUTH] Login service finished");

        if (result == null)
            return BadRequest(new { message = "Error" });

        string? token = tokenService.CreateToken(result);

        Console.WriteLine("[AUTH] Token created");

        return Ok(new
        {
            message = "Login successful",
            id = result.Id,
            token
        });
    }
}
