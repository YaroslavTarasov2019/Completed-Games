using Microsoft.AspNetCore.Mvc;
using SiteServer.Controllers.Details;
using SiteServer.Model;

namespace SiteServer.Controllers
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

        [HttpGet("getListOfCompanies")]
        public async Task<ActionResult<IEnumerable<string>>> getListOfCompanies()
        {
            var data = _detailsService.GetListOfCompanies();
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

        [HttpGet("game-details/{id}")]
        public async Task<IActionResult> GetGameDetails(int id)
        {
            var details = await _detailsService.GetGameDetailsAsync(id);
            if (details == null)
                return NotFound();

            return Ok(details);
        }

        [HttpPost("increase-game-count/{id}")]
        public IActionResult IncreaseCount(int id)
        {
            var game = _detailsService.GetOne_countWalkthrough_ById_Game(id);
            if (game == null)
                return NotFound();
            
            _detailsService.Update_countWalkthrough_Value(game, game.Value + 1);
            return Ok(new { message = "Операция успешно выполнена" });
        }

        [HttpPost("change-grade/{id}/{player}/{grade}")]
        public IActionResult ChangeGrade(int id, int player, int grade)
        {
            var game = _detailsService.GetOne_grade_ById_GameandPlayer(id, player);
            if (game == null)
                return NotFound();
            
            _detailsService.Update_grade_Grade_Value(game, grade);
            return Ok(new { message = "Операция успешно выполнена" });
        }
    }
}
