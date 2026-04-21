using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using System.Numerics;

namespace GameCatalog.Api.Services
{
    public class HomeService : IHomeService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IGet_Count_Repository _get_Count_Repository;
        private readonly ISum_Repository _sum_Repository;

        public HomeService(IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository, IGet_Count_Repository get_Count_Repository, ISum_Repository sum_Repository)
        {
            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
            _get_Count_Repository = get_Count_Repository;
            _sum_Repository = sum_Repository;
        }

        public async Task<GameDetailsSmallDto?> GetGameDetailsSmallAsync(int id)
        {
            var gameEntity = await _get_One_Repository.FindById_Game_listgame_Async(id);
            if (gameEntity == null) return null;

            var game = gameEntity;

            var count = await _get_One_Repository.GetById_Game_countWalkthrough_Async(id);
            var gradeY = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 4);
            var gradeD = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 3);

            return new GameDetailsSmallDto
            {
                id = game!.Id,
                name = game!.Name,
                year = game!.Year,
                image = game!.Id,
                count = count?.Value,
                gradeY = gradeY?.Grade_Value,
                gradeD = gradeD?.Grade_Value
            };
        }

        public async Task<List<WishlistData>> GetGamesinWishList(GetUserIDRequest request)
        {
            List<CatalogModel> entities_all = await _get_List_Repository.GetGamesWithDetailsAsync(request);

            var entities = entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList();

            entities = (from e in entities
                          join g in _get_List_Repository.GetTable_Wishlist_ByPlayer(request.UserId) on e.Id equals g.Id_Game where g.Status == "OPEN"
                          select e).ToList();

            return entities.Select(game => new WishlistData
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Image = game.Id,
                Count = game.Count
            }).ToList();
        }

        public int AmountofDiffGames()
        {
            int count_game = _get_Count_Repository.GetGameCount();
            if (count_game > 0)
            {
                return count_game;
            }
            return 0;
        }
    }
}
