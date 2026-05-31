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
            return Check_and_return(_get_Count_Repository.GetCount_own_ByPlayer(userId), _sum_Repository.Sum_own_price_ByPlayer(userId));
        }

        public int AverageAmountMoneyOnGamesByPlayerandShop(int userId, int shop)
        {
            return Check_and_return(_get_Count_Repository.GetCount_own_ByPlayerandShop(userId, shop), _sum_Repository.Sum_own_price_ByPlayerandShop(userId, shop));
        }

        public int AmountofDifferentGamesDoneByPlayer(int userId)
        {
            return Check_and_return(_get_Count_Repository.GetCountDoneDifferentGamesByPlayer(userId));
        }

        public int AmountofDifferentGamesDoneByAllPlayers()
        {
            return Check_and_return(_get_Count_Repository.GetCountDoneDifferentGamesByAllPlayers());
        }

        public int AmountofWalkthrough()
        {
            return Check_and_return(_sum_Repository.Sum_walkthrough_count());
        }

        private int Check_and_return(int count_game)
        {
            if (count_game > 0)
                return count_game;      
            return 0;
        }

        private int Check_and_return(int count_game, double sum_game)
        {
            if (count_game > 0)
                return Convert.ToInt32(sum_game / count_game);        
            return 0;
        }
    }
}
