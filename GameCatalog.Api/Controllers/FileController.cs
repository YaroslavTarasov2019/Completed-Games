using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Services;

namespace GameCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : Controller
    {
        private readonly IFileService _fileService;

        public FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

   /*    [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] int gameId)
        {
            try
            {
                var (fileName, fileId) = await _fileService.UploadAsync(file, gameId);
                return Ok(new { fileName, fileId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("countImagesStartingWithGameID")]
        public IActionResult CountImagesStartingWith1([FromQuery] int id)
        {
            var count = _fileService.CountImagesStartingWithGameId(id);
            return Ok(new { count });
        }

        */
    }
}
