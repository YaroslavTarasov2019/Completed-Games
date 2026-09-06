using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services;

public class CatalogService(IGet_List_Repository get_list_repository) : ICatalogService
{
    public async Task<List<CatalogData>> GetGamesAsync()
    {
        List<CatalogModel> entities_all = await get_list_repository.GetGamesWithDetailsAsync();

        return entities_all
            .OrderBy(e => e.Serie)
            .ThenBy(e => e.Year)
            .Select(game => new CatalogData
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Count = game.Count
            }).ToList();
    }

    public async Task<List<CatalogDataLight>> GetGamesLightAsync(int userId)
    {
        List<CatalogModel2> entities_all = await get_list_repository.GetGamesWithDetailsAsync(userId);

        return entities_all
            .OrderBy(e => e.Serie)
            .ThenBy(e => e.Year)
            .Select(game => new CatalogDataLight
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
