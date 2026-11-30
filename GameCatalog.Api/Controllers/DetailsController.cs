using System.Security.Claims;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DetailsController(IDetailsService detailsService) : Controller
{
    [HttpPost("submitNewDeveloper")]
    public IActionResult SubmitNewDeveloper([FromBody] SubmitDeveloperDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            detailsService.AddDeveloperToGame(data);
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
            detailsService.AddPublisherToGame(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewLanguage")]
    public IActionResult SubmitNewLanguage([FromBody] SubmitLanguageDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewLanguage(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewCommentForGame")]
    public IActionResult SubmitNewCommentForGame([FromBody] SubmitCommentForGameDto data)
    {
        if (data == null)   return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewCommentForGame(data);
            return Ok(new { message = "Данные успешно получены!" });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewPlatform")]
    public IActionResult SubmitNewPlatform([FromBody] SubmitPlatformDto data)
    {
        if (data == null) return BadRequest("Нет данных");

        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewPlatform(data, userId);
            return Ok(new { message = "Данные успешно получены!" });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewOwn")]
    public async Task<IActionResult> SubmitNewOwn([FromBody] SubmitOwnDto data)
    {
        if (data == null) return BadRequest("Нет данных");

        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            await detailsService.SubmitNewOwn(data, userId);
            return Ok(new { message = "Данные успешно получены!" });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewDLC")]
    public IActionResult SubmitNewDLC([FromBody] SubmitDLCDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewDLC(data, userId);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewAchievement")]
    public IActionResult SubmitNewAchievement([FromBody] SubmitAchievementDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");
        
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewAchievement(data, userId);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewAchievementsInShop")]
    public IActionResult SubmitNewAchievementInShop([FromBody] SubmitAchievementInShopDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewAchievementInShop(data, userId);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewAchievementInGame")]
    public IActionResult SubmitNewAchievementInGame([FromBody] SubmitAchievementInGameDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");
        
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewAchievementInGame(data, userId);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [Authorize]
    [HttpPost("submitNewAchievementHighDifficulty")]
    public IActionResult SubmitNewAchievementHighDifficulty([FromBody] SubmitAchievementHighDifficultyDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (ModelState.IsValid)
        {
            detailsService.SubmitNewAchievementHighDifficulty(data, userId);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeDeveloper")]
    public async Task<IActionResult> RemoveDeveloper([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveDeveloper(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeAchievements")]
    public async Task<IActionResult> RemoveAchievements([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveAchievements(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeAchievementsInGame")]
    public async Task<IActionResult> RemoveAchievementsInGame([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveAchievementsInGame(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeAchievementsHighDifficulty")]
    public async Task<IActionResult> RemoveAchievementsHighDifficulty([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveAchievementsHighDifficulty(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeDLC")]
    public async Task<IActionResult> RemoveDLC([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveDLC(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeAchievementsInShop")]
    public async Task<IActionResult> RemoveAchievementsInShop([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveAchievementsInShop(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removePublisher")]
    public async Task<IActionResult> RemovePublisher([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemovePublisher(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removeLanguage")]
    public async Task<IActionResult> RemoveLanguage([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemoveLanguage(data);
            return Ok(new
            {
                message = "Данные успешно получены!"
            });
        }
        return BadRequest("Некорректные данные.");
    }

    [HttpPost("removePlatform")]
    public async Task<IActionResult> RemovePlatform([FromBody] ValueDto data)
    {
        if (data == null)
            return BadRequest("Нет данных");

        if (ModelState.IsValid)
        {
            await detailsService.RemovePlatform(data);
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
        var data = detailsService.GetListOfCompanies();
        return Ok(data);
    }

    [HttpGet("getListOfPlatforms")]
    public async Task<ActionResult<IEnumerable<string>>> GetListOfPlatforms()
    {
        var data = detailsService.GetListOfPlatforms();
        return Ok(data);
    }

    [HttpGet("getListOfShops")]
    public async Task<ActionResult<IEnumerable<string>>> GetListOfShops()
    {
        Console.WriteLine("EEEEEEEEEEEEEEEEEEEEEEEEEEEE");
        var data = detailsService.GetListOfShops();
        return Ok(data);
    }

    [HttpPost("toReplay/{id}/{player}")]
    public IActionResult ToReplay(int id, int player)
    {
        var game = detailsService.GetOne_wannaReplayGame_ById_GameandPlayer(id, player);
        if (game != null)
            return NotFound();

        detailsService.Add_To_wannaReplayGame(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("toWishlist/{id}/{player}")]
    public IActionResult ToWishlist(int id, int player)
    {
        var game = detailsService.GetOne_wishList_ById_GameandPlayer(id, player);
        if (game != null)
            return NotFound();

        detailsService.Add_To_wishList(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("ReplayRemove/{id}/{player}")]
    public IActionResult ReplayRemove(int id, int player)
    {
        var game = detailsService.GetOne_wannaReplayGame_ById_GameandPlayer(id, player);
        if (game == null)
            return NotFound();

        detailsService.Remove_From_wannaReplayGame(id, player);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("WishlistRemove/{id}/{player}")]
    public IActionResult WishlistRemove(int id, int player)
    {
        var game = detailsService.GetOne_wishList_ById_GameandPlayer(id, player);
        if (game == null)
            return NotFound();

        detailsService.Remove_From_wishList(id, player);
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
        var details = await detailsService.GetGameDetailsAsync(id, userId);
        if (details == null)    return NotFound();
        return Ok(details);
    }

    [Authorize]
    [HttpPost("increase-game-count")]
    public IActionResult IncreaseCount([FromBody] GameIdDto value)
    {
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        if (value.GameId <= 0 ||
            value.Players == null ||
            value.Players.Count == 0 ||
            !new[] { "SINGLE", "DUO", "QUEUE" }.Contains(value.Type))
        {
            return BadRequest("Invalid data");
        }

        // Пользователь, отправивший запрос, обязательно должен быть участником.
        if (!value.Players.Contains(userId))
            return BadRequest("Current user must be a participant");

        // Убираем дубликаты.
        var players = value.Players.Distinct().OrderBy(x => x).ToList();

        if (value.Type == "SINGLE" && players.Count != 1)
            return BadRequest("SINGLE requires exactly one player");

        if (value.Type != "SINGLE" && players.Count < 2)
            return BadRequest("DUO and QUEUE require at least two players");

        var walkthrough = detailsService.GetWalkthrough(
            value.GameId,
            value.Type,
            players
        );

        if (walkthrough == null)
        {
            detailsService.AddWalkthrough(
                value.GameId,
                value.Type,
                players
            );

            detailsService.Add_string_to_news_now_increase_count(
                value.GameId,
                userId,
                1
            );
        }
        else
        {
            detailsService.Update_countWalkthrough_Value(
                walkthrough,
                walkthrough.Value + 1
            );

            detailsService.Add_string_to_news_now_increase_count(
                value.GameId,
                userId,
                walkthrough.Value + 1
            );
        }

        return Ok(new { message = "Операция успешно выполнена" });
    }

    [HttpPost("increase-dlc-done-count")]
    public IActionResult IncreaseDlcDoneCount([FromBody] DLCIdDto value)
    {
        var dlc = detailsService.GetOne_dlc_ByDLC_Id(value.DLCId);
        if (dlc == null)    return NotFound();
        detailsService.Update_dlc_Count(dlc, dlc.Count + 1);
        return Ok(new { message = "Операция успешно выполнена" });
    }

    [Authorize]
    [HttpPost("change-grade/{id}/{grade}")]
    public IActionResult ChangeGrade(int id, int grade)
    {
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();

        var game = detailsService.GetOne_grade_ById_GameandPlayer(id, userId);
        if (game == null)
        {
            detailsService.Add_grade(id, grade, userId);
        }
        else
        {
            detailsService.Update_grade_Grade_Value(game, grade);
        }

        detailsService.Add_string_to_news_now_changed_grade(id, grade, userId);

        return Ok(new { message = "Операция успешно выполнена" });
    }

    [Authorize]
    [HttpGet("get-grade/{id}")]
    public async Task<IActionResult> GetGrade(int id)
    {
        if (id <= 0)    return BadRequest("Invalid id");
        int userId = GetUserId();
        if (userId == -401) return Unauthorized();
        var details = await detailsService.GetGradeAsync(id, userId);
        if (details == null)    return NotFound();
        return Ok(details);
    }

    [Authorize]
    [HttpPost("getCommentForGameByGameId")]
    public IActionResult GetCommentForGameByGameId([FromBody] CommentForGameByGameIDandUserId data)
    {
        if (ModelState.IsValid)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out var parsedUserId)) return Unauthorized();

            string value = detailsService.GetCommentForGameByGameIdandUserId(data.GameId, parsedUserId);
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
    public string Type { get; set; } = "SINGLE";
    public List<int> Players { get; set; } = new();
}


