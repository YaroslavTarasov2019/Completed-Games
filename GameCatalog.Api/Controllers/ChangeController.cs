using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChangeController : Controller
    {
        private readonly IChangeService _changeService;

        public ChangeController(IChangeService changeService)
        {
            _changeService = changeService;
        }

        [HttpPost("getcards")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCards([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId));
            return Ok(cards);
        }

        [HttpPost("getcards-g1")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG1([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 1);
            return Ok(cards);
        }

        [HttpPost("getcards-g2")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG2([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 2);
            return Ok(cards);
        }

        [HttpPost("getcards-g3")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG3([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 3);
            return Ok(cards);
        }

        [HttpPost("getcards-g4")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG4([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 4);
            return Ok(cards);
        }

        [HttpPost("getcards-g5")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG5([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 5);
            return Ok(cards);
        }

        [HttpPost("getcards-g6")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG6([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 6);
            return Ok(cards);
        }

        [HttpPost("getcards-g7")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG7([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 7);
            return Ok(cards);
        }

        [HttpPost("getcards-g8")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsG8([FromBody] GetUserIDRequest request)
        {
            var cards = await _changeService.GetCards(Convert.ToInt32(request.UserId), 8);
            return Ok(cards);
        }

        [HttpPost("create-group")]
        public async Task<ActionResult> CreateGroup([FromBody] GetGroupGames request)
        {
            await _changeService.CreateGroup(request);
            return Ok();
        }

        [HttpPost("delete-group")]
        public async Task<ActionResult> DeleteGroup([FromBody] GroupIDRequest request)
        {
            await _changeService.DeleteGroup(request);
            return Ok();
        }

        [HttpPut("update-cards")]
        public async Task<IActionResult> UpdateCards([FromBody] List<Card> cards)
        {
            if (cards == null || cards.Count == 0)
                return BadRequest("No cards provided.");

            try
            {
                await _changeService.UpdateCardsAsync(cards);
                return Ok(new { message = "Cards updated successfully!" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating cards.");
            }
        }

        [HttpPost("change-grade-for-one-card")]
        public async Task<IActionResult> UpdateCard([FromBody] CardData card)
        {
            if (card == null)
                return BadRequest("No card provided.");

            try
            {
                await _changeService.UpdateCardAsync(card);
                return Ok(new { message = "Card updated successfully!" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating card.");
            }
        }
    }


}
