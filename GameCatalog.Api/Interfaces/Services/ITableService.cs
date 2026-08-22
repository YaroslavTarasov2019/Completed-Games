using GameCatalog.Api.Model.Authentication;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface ITableService
    {
        void AddRowDB(TableRow model);
        IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton);
        IEnumerable<IDictionary<string, object>> GetTableDataByNameCropped(string submitButton);
    }
}
