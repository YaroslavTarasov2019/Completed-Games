using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IStatisticsService
    {
        int AverageAmountMoneyOnGamesByPlayer(int userId);
        int AverageAmountMoneyOnGamesByPlayerandShop(int userId, int shop);
        int AmountofDifferentGamesDoneByPlayer(int userId);
        int AmountofDifferentGamesDoneByAllPlayers();
        int AmountofWalkthrough();
        TableDataandTableColumn SumOfMoney(int userId);
    }
}
