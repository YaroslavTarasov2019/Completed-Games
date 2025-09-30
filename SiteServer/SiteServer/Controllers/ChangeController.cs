using Microsoft.AspNetCore.Mvc;
using SiteServer.Model;
using SiteServer.Contexts;
using Microsoft.EntityFrameworkCore;
using SiteServer.Controllers.Details;
using static SiteServer.Controllers.HomeController;

namespace SiteServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChangeController : Controller
    {
        private readonly IDetailsService _detailsService;
        private readonly DBContext _appDBContext;

        public ChangeController(IDetailsService detailsService, DBContext appDBContext)
        {
            _appDBContext = appDBContext;
            _detailsService = detailsService;
        }

        [HttpPost("getcards")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCards([FromBody] GetCardsRequest request)
        {
            var userId = request.UserId;
            var a = await (from grade in _appDBContext.grade
                           join game in _appDBContext.listgame on grade.Id_Game equals game.Id
                           where grade.Player == Convert.ToInt32(userId) && grade.Grade_Value != 0
                           select new Card
                           {
                               Id = grade.Id,
                               Id_Game = grade.Id_Game,
                               Player = grade.Player,
                               Line = grade.Grade_Value,
                               Name = game.Name
                           }).ToListAsync();

            return a;
        }

        [HttpPut("update-cards")]
        public async Task<IActionResult> UpdateCards([FromBody] List<Card> cards)
        {
            if (cards == null || cards.Count == 0)
                return BadRequest("No cards provided.");

            foreach (var card in cards)
            {
                var existingCard = await _appDBContext.grade.FindAsync(card.Id);
                if (existingCard != null)
                    existingCard.Grade_Value = card.Line_New;
            }
            await _appDBContext.SaveChangesAsync();
            return Ok(new { message = "Cards updated successfully!" });
        }
    }
}
