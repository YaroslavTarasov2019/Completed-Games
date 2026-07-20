using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface ICatalogService
    {
        Task<List<CatalogData>> GetGamesAsync(GetUserIDRequest data);
        Task<List<CatalogDataLight>> GetGamesLightAsync(GetUserIDRequest data);
    }
}
