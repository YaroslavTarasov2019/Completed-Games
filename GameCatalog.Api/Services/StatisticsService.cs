using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using System.Numerics;

namespace GameCatalog.Api.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IGet_Count_Repository _get_Count_Repository;
        private readonly ISum_Repository _sum_Repository;

        public StatisticsService(IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository, IGet_Count_Repository get_Count_Repository, ISum_Repository sum_Repository)
        {
            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
            _get_Count_Repository = get_Count_Repository;
            _sum_Repository = sum_Repository;
        }

        public int AverageAmountMoneyOnGamesByPlayer(int userId)
        {
            int count_game = _get_Count_Repository.GetCount_own_ByPlayer(userId);
            double sum_game = _sum_Repository.Sum_own_price_ByPlayer(userId);
            if (count_game > 0)
            {
                return Convert.ToInt32(sum_game / count_game);
            }
            return 0;
        }

        public int AverageAmountMoneyOnGamesByPlayerandShop(int userId, int shop)
        {
            int count_game = _get_Count_Repository.GetCount_own_ByPlayerandShop(userId, shop);
            double sum_game = _sum_Repository.Sum_own_price_ByPlayerandShop(userId, shop);
            if (count_game > 0)
            {
                return Convert.ToInt32(sum_game / count_game);
            }
            return 0;
        }

        public int AmountofDifferentGamesDoneByPlayer(int userId)
        {
            int count_game = _get_Count_Repository.GetCountDoneDifferentGamesByPlayer(userId);
            if (count_game > 0)
            {
                return count_game;
            }
            return 0;
        }

        public int AmountofDifferentGamesDoneByAllPlayers()
        {
            int count_game = _get_Count_Repository.GetCountDoneDifferentGamesByAllPlayers();
            if (count_game > 0)
            {
                return count_game;
            }
            return 0;
        }

        public int AmountofWalkthrough()
        {
            int count_game = _sum_Repository.Sum_walkthrough_count();
            if (count_game > 0)
            {
                return count_game;
            }
            return 0;
        }
    }
}
