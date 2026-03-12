using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;

namespace GameCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("averageAmountMoneyOnGamesByPlayer")]
        public IActionResult AverageAmountMoneyOnGamesByPlayer([FromQuery] int userId)
        {
            var count = _statisticsService.AverageAmountMoneyOnGamesByPlayer(userId);
            return Ok(new { count });
        }

        [HttpGet("averageAmountMoneyOnGamesByPlayerandShop")]
        public IActionResult AverageAmountMoneyOnGamesByPlayerandShop([FromQuery] int userId, int shop)
        {
            var count = _statisticsService.AverageAmountMoneyOnGamesByPlayerandShop(userId, shop);
            return Ok(new { count });
        }

        [HttpGet("amountofDifferentGamesDoneByPlayer")]
        public IActionResult AmountofDifferentGamesDoneByPlayer([FromQuery] int userId)
        {
            var count = _statisticsService.AmountofDifferentGamesDoneByPlayer(userId);
            return Ok(new { count });
        }

        [HttpGet("amountofDifferentGamesDoneByAllPlayers")]
        public IActionResult AmountofDifferentGamesDoneByAllPlayers()
        {
            var count = _statisticsService.AmountofDifferentGamesDoneByAllPlayers();
            return Ok(new { count });
        }

        [HttpGet("amountofWalkthrough")]
        public IActionResult AmountofWalkthrough()
        {
            var count = _statisticsService.AmountofWalkthrough();
            return Ok(new { count });
        }
    }   
}
