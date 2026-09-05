using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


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

        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out var parsedUserId)) return -401;
            return parsedUserId;
        }
        
        [Authorize]
        [HttpGet("sumOfMoney")]
        public IActionResult SumOfMoney()
        {
            int userId = GetUserId();
            if (userId == -401) return Unauthorized();
            
            var data = _statisticsService.SumOfMoney(userId);


            return Ok(new { tableData = data.tableData , tableColumns = data.tableColumn });
        }
    }   
}
