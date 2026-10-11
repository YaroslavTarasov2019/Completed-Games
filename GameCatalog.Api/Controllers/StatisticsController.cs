using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController(IStatisticsService statisticsService) : ControllerBase
{
    [HttpGet("averageAmountMoneyOnGamesByPlayer")]
    public IActionResult AverageAmountMoneyOnGamesByPlayer([FromQuery] int userId)
    {
        var count = statisticsService.AverageAmountMoneyOnGamesByPlayer(userId);
        return Ok(new { count });
    }

    [HttpGet("averageAmountMoneyOnGamesByPlayerandShop")]
    public IActionResult AverageAmountMoneyOnGamesByPlayerandShop([FromQuery] int userId, int shop)
    {
        var count = statisticsService.AverageAmountMoneyOnGamesByPlayerandShop(userId, shop);
        return Ok(new { count });
    }

    [HttpGet("amountofDifferentGamesDoneByPlayer")]
    public IActionResult AmountofDifferentGamesDoneByPlayer([FromQuery] int userId)
    {
        var count = statisticsService.AmountofDifferentGamesDoneByPlayer(userId);
        return Ok(new { count });
    }

    [HttpGet("amountofDifferentGamesDoneByAllPlayers")]
    public IActionResult AmountofDifferentGamesDoneByAllPlayers()
    {
        var count = statisticsService.AmountofDifferentGamesDoneByAllPlayers();
        return Ok(new { count });
    }

    [HttpGet("amountofWalkthrough")]
    public IActionResult AmountofWalkthrough()
    {
        var count = statisticsService.AmountofWalkthrough();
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

        var data = statisticsService.SumOfMoney(userId);

        return Ok(new { tableData = data.tableData , tableColumns = data.tableColumn });
    }
}
