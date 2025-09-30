using SiteServer.Model.Authentication;
using SiteServer.Server.Model;

namespace SiteServer.Controllers.Table
{
    public interface ITableService
    {
        void AddRowDB(MyModel model);
    }
}
