using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CatalogController : Controller
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    private int GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userId, out var parsedUserId)) return -401;
        return parsedUserId;
    }

    [OutputCache(Duration = 86400, Tags = new[] { "games" })]
    [HttpGet("data-endpoint2")]
    public async Task<ActionResult<IEnumerable<string>>> GetGames()
    {
        return Ok(await _catalogService.GetGamesAsync());
    }

    [Authorize]
    [HttpPost("get-games-light")]
    public async Task<ActionResult<IEnumerable<string>>> GetGamesLight()
    {
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();
        return Ok(await _catalogService.GetGamesLightAsync(userId));
    }
}
