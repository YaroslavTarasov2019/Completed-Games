using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.OutputCaching;

namespace GameCatalog.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DiagramController(IDiagramService diagramService) : Controller
{
    [OutputCache(Duration = 86400, Tags = new[] { "diagrams" })]
    [HttpGet("diagram")]
    public IActionResult GetDataDia([FromQuery] string diagram)
    {
        if (string.IsNullOrWhiteSpace(diagram))
            return BadRequest("Некорректные данные: diagram parameter missing.");

        var dataPoints = diagramService.Diagrams_Choosing(diagram);

        return Ok(new
        {
            message = "Данные успешно получены!",
            data = dataPoints.Select(dp => dp.Y).ToList(),
            data2 = dataPoints.Select(dp => dp.Z).ToList(),
            labels = dataPoints.Select(dp => dp.Label).ToList()
        });
    }
}
