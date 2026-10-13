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
        Player? result;

        try
        {
            Console.WriteLine("[AUTH] Before database login");
            result = await authService.Login(model);
            Console.WriteLine("[AUTH] After database login");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AUTH DB ERROR] {ex}");

            return StatusCode(500, new
            {
                stage = "database_login",
                errorType = ex.GetType().Name,
                message = ex.Message
            });
        }

        if (result == null)
            return BadRequest(new { message = "Error" });

        try
        {
            Console.WriteLine("[AUTH] Before token creation");
            string? token = tokenService.CreateToken(result);
            Console.WriteLine("[AUTH] After token creation");

            return Ok(new
            {
                message = "Login successful",
                id = result.Id,
                token
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("AAAAAAAA");
            Console.WriteLine($"[AUTH DB ERROR] {ex}");

            return StatusCode(500, new
            {
                stage = "database_login",
                errorType = ex.GetType().Name,
                message = ex.Message
            });
        }
    }

    [HttpGet("version")]
    public IActionResult Version()
    {
        return Ok(new { version = "2026-10-13-2" });
    }
}
