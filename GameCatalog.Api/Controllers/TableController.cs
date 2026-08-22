using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : Controller
    {
        private readonly ITableService _tableService; 

        public TableController(ITableService tableService)
        {
            _tableService = tableService;
        }

        [HttpPost("submitNewTableData")]
        public IActionResult SubmitNewTableData([FromBody] TableRowDto data)
        {
            if (ModelState.IsValid)
            {
                _tableService.AddRowDB(new TableRow { Table = data.Table, Value1 = data.Value1, Value2 = data.Value2, Value3 = data.Value3, Value4 = data.Value4, Value5 = data.Value5, Value6 = data.Value6 });
                return Ok(new { message = "Данные успешно получены!" });
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("get")]
        public IActionResult GetData([FromBody] Dictionary<string, string> data)
        {
            if (ModelState.IsValid)
            {
                if (data.TryGetValue("table", out string? table))
                {
                    return Ok(new
                    {
                        message = "Данные успешно получены!",
                        data = _tableService.GetTableDataByName(table)
                    });
                }
                return BadRequest("Некорректные данные: table parameter missing.");
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("getCropped")]
        public IActionResult GetDataCropped([FromBody] Dictionary<string, string> data)
        {
            if (ModelState.IsValid)
            {
                if (data.TryGetValue("table", out string? table))
                {
                    return Ok(new
                    {
                        message = "Данные успешно получены!",
                        data = _tableService.GetTableDataByNameCropped(table)
                    });
                }
                return BadRequest("Некорректные данные: table parameter missing.");
            }
            return BadRequest("Некорректные данные.");
        }
    }
}
