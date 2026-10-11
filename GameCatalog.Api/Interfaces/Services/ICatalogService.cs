using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services;

public interface ICatalogService
{
    Task<CountItemsResponse> GetCountOfGamesAsync();
    Task<CatalogDataAndCountShort> GetGamesAsync(int page, int pageSize);
    Task<CatalogDataAndCountShort> GetDataWithFiltersAsync(int page, int pageSize, string filterText, int minValue, int maxValue);
    Task<CatalogDataAndCountShort> GetDataWithFiltersExceptFilterTextAsync(int page, int pageSize, int minValue, int maxValue);
    Task<List<CatalogDataLight>> GetGamesLightAsync(int userId);
}
