using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface IStatisticsService
    {
        int AverageAmountMoneyOnGamesByPlayer(int userId);
        int AverageAmountMoneyOnGamesByPlayerandShop(int userId, int shop);
        int AmountofDifferentGamesDoneByPlayer(int userId);
        int AmountofDifferentGamesDoneByAllPlayers();
        int AmountofWalkthrough();
    }
}
