using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Controllers
{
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
            if (data == null)
                return BadRequest("Нет данных");

            if (ModelState.IsValid)
            {
                _detailsService.SubmitNewCommentForGame(data);                
                return Ok(new
                {
                    message = "Данные успешно получены!"
                });
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("submitNewPlatform")]
        public IActionResult SubmitNewPlatform([FromBody] SubmitPlatformDto data)
        {
            if (data == null)
                return BadRequest("Нет данных");

            if (ModelState.IsValid)
            {
                _detailsService.SubmitNewPlatform(data);
                return Ok(new
                {
                    message = "Данные успешно получены!"
                });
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
        public async Task<ActionResult<IEnumerable<string>>> getListOfCompanies()
        {
            var data = _detailsService.GetListOfCompanies();
            return Ok(data);
        }

        [HttpGet("getListOfPlatforms")]
        public async Task<ActionResult<IEnumerable<string>>> getListOfPlatforms()
        {
            var data = _detailsService.GetListOfPlatforms();
            return Ok(data);
        }

        [HttpPost("toReplay/{id}/{player}")]
        public IActionResult toReplay(int id, int player)
        {
            var game = _detailsService.GetOne_wannaReplayGame_ById_GameandPlayer(id, player);
            if (game != null)
                return NotFound();
            
            _detailsService.Add_To_wannaReplayGame(id, player);
            return Ok(new { message = "Операция успешно выполнена" });
        }

        [HttpPost("toWishlist/{id}/{player}")]
        public IActionResult toWishlist(int id, int player)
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

        [HttpPost("game-details")]
        public async Task<IActionResult> GetGameDetails([FromBody] GameDetailsRequest request)
        {
            if (request == null || request.id <= 0)
                return BadRequest("Invalid id");

            var details = await _detailsService.GetGameDetailsAsync(request.id, request.userId);

            if (details == null)
                return NotFound();

            return Ok(details);
        }

        [HttpPost("increase-game-count")]
        public IActionResult IncreaseCount([FromBody] GameIdUserIdDto value)
        {
            var game = _detailsService.GetOne_countWalkthrough_ById_Game(value.GameId, value.UserId);
            if (game == null)
                _detailsService.Add_To_countWalkthrough_and_To_countPlayer(value.GameId, value.UserId);
            else
            {
                _detailsService.Update_countWalkthrough_Value(game, game.Value + 1);
            }
            return Ok(new { message = "Операция успешно выполнена" });
        }

        [HttpPost("increase-dlc-done-count")]
        public IActionResult IncreaseDlcDoneCount([FromBody] DLCIdDto value)
        {
            var dlc = _detailsService.GetOne_dlc_ByDLC_Id(value.DLCId);
            if (dlc == null)
                return NotFound();

            _detailsService.Update_dlc_Count(dlc, dlc.Count + 1);
            return Ok(new { message = "Операция успешно выполнена" });
        }

        [HttpPost("change-grade/{id}/{player}/{grade}")]
        public IActionResult ChangeGrade(int id, int player, int grade)
        {
            var game = _detailsService.GetOne_grade_ById_GameandPlayer(id, player);
            if (game == null)
                _detailsService.Add_grade(id, grade, player);
            else
            {
                _detailsService.Update_grade_Grade_Value(game, grade);
            }
            
            return Ok(new { message = "Операция успешно выполнена" });
        }

        [HttpPost("getCommentForGameByGameIdandUserId")]
        public IActionResult GetCommentForGameByGameIdandUserId([FromBody] CommentForGameByGameIDandUserId data)
        {
            if (ModelState.IsValid)
            {
                string value = _detailsService.GetCommentForGameByGameIdandUserId(data);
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

    public class GameIdUserIdDto
    {
        public int GameId { get; set; }
        public int UserId { get; set; }
    }

    public class GameDetailsRequest
    {
        public int id { get; set; }
        public int userId { get; set; }
    }

}
