using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : Controller
    {
        private readonly ICatalogService _catalogService;

        public CatalogController(ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        [HttpPost("data-endpoint2")]
        public async Task<ActionResult<IEnumerable<string>>> GetGames([FromBody] GetUserIDRequest data)
        {
            return Ok(await _catalogService.GetGamesAsync(data));
        }

        [HttpPost("get-games-light")]
        public async Task<ActionResult<IEnumerable<string>>> GetGamesLight([FromBody] GetUserIDRequest data)
        {
            return Ok(await _catalogService.GetGamesLightAsync(data));
        }
    }
}
