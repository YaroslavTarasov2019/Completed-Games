using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services;

public interface IOwnershipService
{
    List<GameShopInfo> GetTableDataByNameOwn();
    void AddPurchaseService(MyModel2 data);
    void AttachPurchaseToGame(MyModel3 data);
}
