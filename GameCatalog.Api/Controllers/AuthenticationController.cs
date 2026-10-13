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

        try
        {
            Player? result = await authService.Login(model);
            Console.WriteLine("[AUTH] Authentication service finished");

            if (result == null)
                return BadRequest(new { message = "Error" });

            Console.WriteLine("[AUTH] Player found");

            string? token = tokenService.CreateToken(result);
            Console.WriteLine("[AUTH] Token created");

            return Ok(new
            {
                message = "Login successful",
                id = result.Id,
                token
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AUTH ERROR] {ex}");
            throw;
        }
    }

    [HttpGet("version")]
    public IActionResult Version()
    {
        return Ok(new { version = "2026-10-13-2" });
    }
}
