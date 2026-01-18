namespace SiteServer.Interfaces.Services
{
    public interface IOwnershipService
    {
        IEnumerable<IDictionary<string, object>> GetTableDataByNameOwn();
    }
}
