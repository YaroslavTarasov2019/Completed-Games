using Microsoft.AspNetCore.Mvc;
using SiteServer.Controllers.Table;
using SiteServer.Server.Model;
using SiteServer.Utility;

namespace SiteServer.Controllers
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
        public IActionResult SubmitNewTableData([FromBody] MyModel data)
        {
            if (ModelState.IsValid)
            {
                _tableService.AddRowDB(data);
                return Ok(new { message = "Данные успешно получены!" });
            }
            return BadRequest("Некорректные данные.");
        }

        [HttpPost("get")]
        public IActionResult GetData([FromBody] Dictionary<string, string> data)
        {
            if (ModelState.IsValid)
            {
                if (data.TryGetValue("table", out string table))
                {
                    ListTableModel listTableModel = new ListTableModel();
                    return Ok(new
                    {
                        message = "Данные успешно получены!",
                        data = listTableModel.GetTableDataByName(table)
                    });
                }
                return BadRequest("Некорректные данные: table parameter missing.");
            }
            return BadRequest("Некорректные данные.");
        }
    }
}
