using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly IGet_List_Repository _get_list_repository;

        public CatalogService(IGet_List_Repository get_list_repository)
        {
            _get_list_repository = get_list_repository;
        }

        public async Task<List<CatalogData>> GetGamesAsync()
        {
            List<CatalogModel> entities_all = await _get_list_repository.GetGamesWithDetailsAsync();

            return entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList().Select(game => new CatalogData
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Image = game.Id,
                Count = game.Count,
                EpicY = true ? game.EpicY == "+": false,
                SteamY = true ? game.SteamY == "+" : false,
                UplayY = true ? game.UplayY == "+" : false,
                EpicD = true ? game.EpicD == "+" : false,
                SteamD = true ? game.SteamD == "+" : false,
                UplayD = true ? game.UplayD == "+" : false,
                GradeY = game.GradeY,
                GradeD = game.GradeD
            }).ToList();
        }
    }
}
