using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReplayController : Controller
    {
        private readonly IReplayService _replayService;

        public ReplayController(IReplayService replayService)
        {
            _replayService = replayService;
        }

        [HttpPost("replay-data")]
        public async Task<ActionResult<IEnumerable<string>>> GetGames_Replay([FromBody] GetUserIDRequest request)
        {
            return Ok(await _replayService.GetGames_Replay_Data(Convert.ToInt32(request.UserId)));
        }
    }
}
