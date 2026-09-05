using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet("gameidname/{id}")]
        public async Task<IActionResult> GetGameDetails(int id)
        {
            var details = await _homeService.GetGameDetailsSmallAsync(id);
            if (details == null)
                return NotFound();

            return Ok(details);
        }

        [HttpPost("get")]
        public async Task<ActionResult<IEnumerable<string>>> GetGamesinWishList([FromBody] GetUserIDRequest request)
        {
            return Ok(await _homeService.GetGamesinWishList(request.UserId));
        }

        [HttpGet("getRandomId")]
        public IActionResult GetRandomId()
        {
            var count = _homeService.AmountofDiffGames();

            if (count <= 0)
                return BadRequest("No games found.");

            var random = new Random();
            int randomId = random.Next(1, count + 1);

            return Ok(new { count = randomId });
        }
    }   
}
