using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IOwnershipService
    {
        IEnumerable<IDictionary<string, object>> GetTableDataByNameOwn();
        void AddPurchaseService(MyModel2 data);
        void AttachPurchaseToGame(MyModel3 data);
    }
}
