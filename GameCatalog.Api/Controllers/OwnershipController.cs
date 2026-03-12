using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnershipController : Controller
    {
        private readonly IOwnershipService _ownershipService; 

        public OwnershipController(IOwnershipService ownershipService)
        {
            _ownershipService = ownershipService;
        }

        [HttpPost("get")]
        public IActionResult GetData([FromBody] Dictionary<string, int> data)
        {
            if (ModelState.IsValid)
            {
                if (data.TryGetValue("user", out int userId))
                {
                    return Ok(new
                    {
                        message = "Данные успешно получены!",
                        data = _ownershipService.GetTableDataByNameOwn()
                    });
                }
                return BadRequest("Некорректные данные: table parameter missing.");
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("addPurchaseService")]
        public IActionResult AddPurchaseService([FromBody] MyModel2 data)
        {
            if (ModelState.IsValid)
            {
                _ownershipService.AddPurchaseService(data);
                return Ok(new { message = "Данные успешно получены!" });
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("attachPurchaseToGame")]
        public IActionResult AttachPurchaseToGame([FromBody] MyModel3 data)
        {
            if (ModelState.IsValid)
            {
                _ownershipService.AttachPurchaseToGame(data);
                return Ok(new { message = "Данные успешно получены!" });
            }
            return BadRequest("Некорректные данные.");
        }
    }
}
