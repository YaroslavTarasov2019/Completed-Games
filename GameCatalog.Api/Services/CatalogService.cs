using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services;

public class CatalogService(IGet_List_Repository get_list_repository) : ICatalogService
{
    public async Task<CountItemsResponse> GetCountOfGamesAsync()
    {
        List<CatalogModel> entities_all = await get_list_repository.GetGamesWithDetailsAsync();
        return new CountItemsResponse
        {
            CountItems = entities_all.Count
        };
    }

    public async Task<CatalogDataAndCountShort> GetGamesAsync(int page, int pageSize)
    {
        List<CatalogModel> entities_all =
            await get_list_repository.GetGamesWithDetailsAsync();

        var catalogDataAndCount = new CatalogDataAndCountShort();

        var data = entities_all
            .OrderBy(e => e.Serie)
            .ThenBy(e => e.Year)
            .Select(game => new CatalogDataShort
            {
                Id = game.Id,
                Name = game.Name,
                Year = game.Year
            })
            .ToList();

        catalogDataAndCount.CountItems = data.Count;

        catalogDataAndCount.Data = data
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return catalogDataAndCount;
    }

    public async Task<CatalogDataAndCountShort> GetDataWithFiltersAsync(int page, int pageSize, int userId, string filterText, int minValue, int maxValue, string selectedMode)
    {
        List<CatalogModel> entities_all =
            await get_list_repository.GetGamesWithDetailsAsync(userId);

        var catalogDataAndCount = new CatalogDataAndCountShort();

        var query = entities_all.Where(game => game.Year >= minValue && game.Year < maxValue);

        if (selectedMode == "play")
        {
            query = query
                .Where(game => game.HasOpenWishListEntry);

        }
        else if (selectedMode == "replay")
        {
            query = query
                .Where(game => game.HasOpenWannaReplayEntry);

        }
        else if (selectedMode == "completed")
        {
            query = query
                .Where(game => game.HasOpenAchievementPercentInShopEntry);
        }

        var data = query
            
            .OrderBy(game => game.Serie)
            .ThenBy(game => game.Year)
            .Select(game => new CatalogDataShort
            {
                Id = game.Id,
                Name = game.Name,
                Year = game.Year,
            })
            .ToList();

        Console.WriteLine($"FilterText: {filterText}, MinValue: {minValue}, MaxValue: {maxValue}");

        if (!string.IsNullOrWhiteSpace(filterText))
        {
            data = data
                .Where(game => game.Name.Contains(
                    filterText,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        catalogDataAndCount.Data = data
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        catalogDataAndCount.CountItems = data.Count;
        return catalogDataAndCount;
    }

    public async Task<List<CatalogDataLight>> GetGamesLightAsync(int userId)
    {
        List<CatalogModel2> entities_all = await get_list_repository.GetGamesWithDetailsAsyncNew(userId);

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
