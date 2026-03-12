using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GOTYController : Controller
    {
        private readonly IGOTYService _gOTYService;

        public GOTYController(IGOTYService gOTYService)
        {
            _gOTYService = gOTYService;
        }

        [HttpPost("getByYear")]
        public IActionResult GetDataByYear([FromBody] Dictionary<string, string> data)
        {
            if (!ModelState.IsValid)
                return BadRequest("Некорректные данные.");
                        
            if (data.TryGetValue("key", out string? key) && int.TryParse(key, out int userId) && userId != -1)
            {
                return Ok(new
                {
                    message = "Ваши данніе!",
                    data = _gOTYService.GetGamesGroupedByYearWithGotySign(userId)
                });                
            }
            return BadRequest("Некорректные данные: table parameter missing.");            
        }

        [HttpPost("getByOneYear")]
        public IActionResult GetDataByOneYear([FromBody] Dictionary<string, string> data)
        {
            if (!ModelState.IsValid)
                return BadRequest("Некорректные данные.");

            if (data.TryGetValue("key", out string? key) 
                && data.TryGetValue("year", out string? year) 
                && int.TryParse(key, out int userId)
                && int.TryParse(year, out int choosed_year)
                && userId != -1)
            {                
                return Ok(new
                {
                    message = "Ваши данніе!",
                    data = _gOTYService.GetGamesByYearWithGotySign(userId, choosed_year)
                });                
            }
            return BadRequest("Некорректные данные: table parameter missing.");
        }

        [HttpPost("setAsGameOfTheYear")]
        public IActionResult setAsGameOfTheYear([FromBody] Dictionary<string, string> data)
        {
            if (!ModelState.IsValid)
                return BadRequest("Некорректные данные.");

            if (data.TryGetValue("key", out string? key) 
                && data.TryGetValue("param", out string? param) 
                && data.TryGetValue("user", out string? user)
                && key != null 
                && param != null 
                && user != null)
            {
                _gOTYService.SetNewGotyStatusByGame(key, param, user);
                return Ok(new
                {
                    message = "Allt är bra!"
                });
            }
            return BadRequest("Некорректные данные: table parameter missing.");
        }
    }
}
