using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DetailsController : Controller
{
    private readonly IDetailsService _detailsService;

    public DetailsController(IDetailsService detailsService)
    {
        _detailsService = detailsService;
    }

    [HttpPost("submitNewDeveloper")]
    public IActionResult SubmitNewDeveloper([FromBody] SubmitDeveloperDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.AddDeveloperToGame(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewPublisher")]
    public IActionResult SubmitNewPublisher([FromBody] SubmitPublisherDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.AddPublisherToGame(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewLanguage")]
    public IActionResult SubmitNewLanguage([FromBody] SubmitLanguageDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.SubmitNewLanguage(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewCommentForGame")]
    public IActionResult SubmitNewCommentForGame([FromBody] SubmitCommentForGameDto data)
    {
        if (data == null)   return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.SubmitNewCommentForGame(data);
            return Ok(new { message = "Данные успешно получены!" });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewPlatform")]
    public IActionResult SubmitNewPlatform([FromBody] SubmitPlatformDto data)
    {
        if (data == null)   return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.SubmitNewPlatform(data);
            return Ok(new { message = "Данные успешно получены!" });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewDLC")]
    public IActionResult SubmitNewDLC([FromBody] SubmitDLCDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.SubmitNewDLC(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("submitNewAchievement")]
    public IActionResult SubmitNewAchievement([FromBody] SubmitAchievementDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            _detailsService.SubmitNewAchievement(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpGet("getListOfCompanies")]
    public async Task<ActionResult<IEnumerable<string>>> GetListOfCompanies()
    {
        var data = _detailsService.GetListOfCompanies();
        return Ok(data);
    }

    [HttpGet("getListOfPlatforms")]
    public async Task<ActionResult<IEnumerable<string>>> GetListOfPlatforms()
    {
        var data = _detailsService.GetListOfPlatforms();
        return Ok(data);
    }

    [HttpPost("toReplay/{id}/{player}")]
    public IActionResult ToReplay(int id, int player)
    {
        var game = _detailsService.GetOne_wannaReplayGame_ById_GameandPlayer(id, player);
        if (game != null)
            return NotFound();

        _detailsService.Add_To_wannaReplayGame(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("toWishlist/{id}/{player}")]
    public IActionResult ToWishlist(int id, int player)
    {
        var game = _detailsService.GetOne_wishList_ById_GameandPlayer(id, player);
        if (game != null)
            return NotFound();

        _detailsService.Add_To_wishList(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("ReplayRemove/{id}/{player}")]
    public IActionResult ReplayRemove(int id, int player)
    {
        var game = _detailsService.GetOne_wannaReplayGame_ById_GameandPlayer(id, player);
        if (game == null)
            return NotFound();

        _detailsService.Remove_From_wannaReplayGame(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("WishlistRemove/{id}/{player}")]
    public IActionResult WishlistRemove(int id, int player)
    {
        var game = _detailsService.GetOne_wishList_ById_GameandPlayer(id, player);
        if (game == null)
            return NotFound();

        _detailsService.Remove_From_wishList(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    private int GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userId, out var parsedUserId)) return -401;
        return parsedUserId;
    }

    [Authorize]
    [HttpGet("game-details/{id}")]
    public async Task<IActionResult> GetGameDetails(int id)
    {
        if (id <= 0)    return BadRequest("Invalid id");
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();
        var details = await _detailsService.GetGameDetailsAsync(id, userId);
        if (details == null)    return NotFound();
        return Ok(details);
    }

    [Authorize]
    [HttpPost("increase-game-count")]
    public IActionResult IncreaseCount([FromBody] GameIdDto value)
    {
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        var game = _detailsService.GetOne_countWalkthrough_ById_Game(value.GameId, userId);
        if (game == null)
        {
            _detailsService.Add_To_countWalkthrough_and_To_countPlayer(value.GameId, userId);
            _detailsService.Add_string_to_news_now_increase_count(value.GameId, userId, 1);
        }
        else
        {
            _detailsService.Update_countWalkthrough_Value(game, game.Value + 1);
            _detailsService.Add_string_to_news_now_increase_count(value.GameId, userId, game.Value + 1);
        }
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("increase-dlc-done-count")]
    public IActionResult IncreaseDlcDoneCount([FromBody] DLCIdDto value)
    {
        var dlc = _detailsService.GetOne_dlc_ByDLC_Id(value.DLCId);
        if (dlc == null)    return NotFound();
        _detailsService.Update_dlc_Count(dlc, dlc.Count + 1);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("change-grade/{id}/{player}/{grade}")]
    public IActionResult ChangeGrade(int id, int player, int grade)
    {
        var game = _detailsService.GetOne_grade_ById_GameandPlayer(id, player);
        if (game == null)
        {
            _detailsService.Add_grade(id, grade, player);
        }
        else
        {
            _detailsService.Update_grade_Grade_Value(game, grade);
        }

        _detailsService.Add_string_to_news_now_changed_grade(id, grade, player);

        return Ok(new { message = "Операция успешно выполнена" });
    }

    [Authorize]
    [HttpPost("getCommentForGameByGameId")]
    public IActionResult GetCommentForGameByGameId([FromBody] CommentForGameByGameIDandUserId data)
    {
        if (ModelState.IsValid)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out var parsedUserId)) return Unauthorized();

            string value = _detailsService.GetCommentForGameByGameIdandUserId(data.GameId, parsedUserId);
            return Ok(new
            {
                message = "Данные успешно получены!",
                data = value
            });
        }
        return BadRequest("Некорректные данные.");
    }
}

public class DLCIdDto
{
    public int DLCId { get; set; }
}

public class GameIdDto
{
    public int GameId { get; set; }
}
