using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteServer.Contexts;
using SiteServer.Controllers.Details;
using SiteServer.DataBaseModel;
using SiteServer.Model;
using SiteServer.Repository.Get_List_Repository;
using SiteServer.Repository.Get_One_Repository;

namespace SiteServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly DBContext _appDBContext;

        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;

        public HomeController(DBContext appDBContext, IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository)
        {
            _appDBContext = appDBContext;

            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
        }

        [HttpGet("replay-data")]
        public async Task<ActionResult<IEnumerable<string>>> GetGames_Replay()
        {
            List<CatalogModel> entities_all = await (from listgame in _appDBContext.listgame
                                  join details in _appDBContext.countWalkthrough on listgame.Id equals details.Id_Game
                                  join details2 in _appDBContext.grade on listgame.Id equals details2.Id_Game
                                  join details3 in _appDBContext.wannaReplayGame on listgame.Id equals details3.Id_Game
                                  where (details2.Player == 3 && details2.Grade_Value > 0 
                                  && details3.Status == "OPEN" && details3.Player == 3)
                                  select new CatalogModel
                                  {
                                      Id = listgame.Id,
                                      Name = listgame.Name,
                                      ImagePath = listgame.Id,
                                      Serie = listgame.Serie,
                                      Year = listgame.Year,
                                      Count = details.Value
                                  }).ToListAsync();

            var entities = entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList();

            var data = entities.Select(game => new { 
                Id = game.Id, Name = game.Name, Serie = game.Serie, Year = game.Year, Image = game.Id, Count = game.Count }).ToList();

            return Ok(data);
        }

        [HttpGet("gameidname/{id}")]
        public async Task<IActionResult> GetGameDetails(int id)
        {
            var details = await GetGameDetailsSmallAsync(id);
            if (details == null)
                return NotFound();

            return Ok(details);
        }


        public async Task<GameDetailsSmallDto?> GetGameDetailsSmallAsync(int id)
        {
            var game = await _get_One_Repository.FindById_Game_listgame_Async(id);
            if (game == null) return null;

            var count = await _get_One_Repository.GetById_Game_countWalkthrough_Async(id);
            var gradeY = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 4);
            var gradeD = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 3);

            return new GameDetailsSmallDto
            {
                id = game.Id,
                name = game.Name,
                year = game.Year,
                image = game.Id,
                count = count?.Value,
                gradeY = gradeY?.Grade_Value,
                gradeD = gradeD?.Grade_Value
            };
        }
    }    
}
