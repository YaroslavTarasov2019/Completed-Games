using SiteServer.Model.Authentication;
using SiteServer.Server.Model;

namespace SiteServer.Interfaces.Services
{
    public interface ITableService
    {
        void AddRowDB(MyModel model);
        IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton);
        IEnumerable<IDictionary<string, object>> GetTableDataByNameCropped(string submitButton);
    }
}
