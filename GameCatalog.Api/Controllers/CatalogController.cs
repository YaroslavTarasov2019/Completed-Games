using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;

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
        public async Task<ActionResult<IEnumerable<string>>> GetGames()
        {
            return Ok(await _catalogService.GetGamesAsync());
        }
    }
}
