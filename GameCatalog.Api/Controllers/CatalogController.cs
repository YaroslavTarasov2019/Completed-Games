using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CatalogController(ICatalogService catalogService) : Controller
{
    private int GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userId, out var parsedUserId)) return -401;
        return parsedUserId;
    }

    [OutputCache(Duration = 86400, Tags = new[] { "gamesAmount" })]
    [HttpGet("getCountOfGames")]
    public async Task<ActionResult<CountItemsResponse>> GetCountOfGames()
    {
        return Ok(await catalogService.GetCountOfGamesAsync());
    }

    [OutputCache(Duration = 86400, Tags = new[] { "games" })]
    [HttpGet("get-games")]
    public async Task<ActionResult<CatalogDataAndCount>> GetGames([FromQuery] int page, [FromQuery] int pageSize)
    {
        return Ok(await catalogService.GetGamesAsync(page, pageSize));
    }

    [HttpGet("getDataWithFilters")]
    public async Task<ActionResult<CatalogDataAndCount>> GetDataWithFilters(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        [FromQuery] string filterText,
        [FromQuery] int minValue,
        [FromQuery] int maxValue)
    {
        Console.WriteLine("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
        return Ok(await catalogService.GetDataWithFiltersAsync(page, pageSize, filterText, minValue, maxValue));
    }

    [HttpGet("getDataWithFiltersExceptFilterText")]
    public async Task<ActionResult<CatalogDataAndCount>> GetDataWithFiltersExceptFilterText(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        [FromQuery] int minValue,
        [FromQuery] int maxValue)
    {
        return Ok(await catalogService.GetDataWithFiltersExceptFilterTextAsync(page, pageSize, minValue, maxValue));
    }

    [Authorize]
    [HttpPost("get-games-light")]
    public async Task<ActionResult<IEnumerable<string>>> GetGamesLight()
    {
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();
        return Ok(await catalogService.GetGamesLightAsync(userId));
    }
}
