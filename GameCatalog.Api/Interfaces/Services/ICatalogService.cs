using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services;

public interface ICatalogService
{
    Task<CountItemsResponse> GetCountOfGamesAsync();
    Task<CatalogDataAndCountShort> GetGamesAsync(int page, int pageSize);
    Task<CatalogDataAndCountShort> GetDataWithFiltersAsync(int page, int pageSize, int userId, string filterText, int minValue, int maxValue, string selectedMode);
    Task<List<CatalogDataLight>> GetGamesLightAsync(int userId);
}
