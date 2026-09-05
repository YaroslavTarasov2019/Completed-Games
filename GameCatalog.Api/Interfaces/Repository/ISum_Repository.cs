using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface ISum_Repository
    {
        double Sum_own_price_ByPlayer(int playerId);
        double Sum_own_price_ByPlayerandShop(int userId, int shop);
        double Sum_own_price_ByPlayerandShopAndUsingCurrency(int userId, int shop);
        int Sum_walkthrough_count();
        int Sum_ById_Game_countWalkthrough(int id_game);
    }
}
