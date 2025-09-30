namespace SiteServer.Controllers.Catalog
{
    public interface ICatalogService
    {
        Task<List<object>> GetGamesAsync();
    }
}
