using SiteServer.Interfaces.Repository;
using SiteServer.Interfaces.Services;

namespace SiteServer.Services
{
    public class OwnershipService : IOwnershipService
    {
        private readonly IGet_List_Repository _get_List_Repository;

        public OwnershipService(IGet_List_Repository get_List_Repository)
        {
            _get_List_Repository = get_List_Repository;
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByNameOwn()
        {
            return _get_List_Repository.Ownership_ModelRet();
        }
    }
}
