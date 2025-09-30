using Microsoft.AspNetCore.Mvc;
using SiteServer.Model;
using SiteServer.Controllers.Diagram;

namespace SiteServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagramController : Controller
    {
        private readonly IDiagramService _diagramService;

        public DiagramController(IDiagramService diagramService)
        {
            _diagramService = diagramService;
        }

        [HttpPost("getDia")]
        public IActionResult GetDataDia([FromBody] Dictionary<string, string> data)
        {
            if (ModelState.IsValid)
            {
                if (data.TryGetValue("diagram", out string diagram))
                {
                    List<DataPoint> dataPoints = new List<DataPoint>();
                    dataPoints = _diagramService.Diagrams_Choosing(diagram);
                    return Ok(new
                    {
                        message = "Данные успешно получены!",
                        data = dataPoints.Select(dp => dp.Y).ToList(),
                        labels = dataPoints.Select(dp => dp.Label).ToList()
                    });
                }
                return BadRequest("Некорректные данные: diagram parameter missing.");
            }
            return BadRequest("Некорректные данные.");
        }
    }
}
