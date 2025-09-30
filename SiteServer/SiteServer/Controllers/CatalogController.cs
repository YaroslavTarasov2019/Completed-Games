using Microsoft.AspNetCore.Mvc;
using SiteServer.Controllers.Catalog;

namespace SiteServer.Controllers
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

        [HttpGet("data-endpoint2")]
        public async Task<ActionResult<IEnumerable<string>>> GetGames()
        {
            var games = await _catalogService.GetGamesAsync();
            return Ok(games);
        }
    }
}
