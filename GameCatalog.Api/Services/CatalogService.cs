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

        public async Task<List<CatalogData>> GetGamesAsync(GetUserIDRequest data)
        {
            List<CatalogModel> entities_all = await _get_list_repository.GetGamesWithDetailsAsync(data);

            return entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList().Select(game => new CatalogData
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Count = game.Count,
                Epic = true ? game.Epic == "+": false,
                Steam = true ? game.Steam == "+" : false,
                Uplay = true ? game.Uplay == "+" : false,
                Grade = game.Grade
            }).ToList();
        }

        public async Task<List<CatalogDataLight>> GetGamesLightAsync(GetUserIDRequest data)
        {
            List<CatalogModel> entities_all = await _get_list_repository.GetGamesWithDetailsAsync(data);

            return entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList().Select(game => new CatalogDataLight
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Count = game.Count,
                Grade = game.Grade
            }).ToList();
        }
    }
}
