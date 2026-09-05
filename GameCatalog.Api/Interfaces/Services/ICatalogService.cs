using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface ICatalogService
    {
        Task<List<CatalogData>> GetGamesAsync();
        Task<List<CatalogDataLight>> GetGamesLightAsync(int userId);
    }
}
