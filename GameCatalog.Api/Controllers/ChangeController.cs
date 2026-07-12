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
    }


}
