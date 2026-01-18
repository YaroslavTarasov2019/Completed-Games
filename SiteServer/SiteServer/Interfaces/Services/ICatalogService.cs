using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface ICatalogService
    {
        Task<List<CatalogData>> GetGamesAsync();
    }
}
