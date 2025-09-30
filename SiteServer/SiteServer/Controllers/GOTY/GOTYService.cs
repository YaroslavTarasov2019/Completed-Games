using SiteServer.Repository.Get_List_Repository;
using SiteServer.Repository.Get_One_Repository;
using SiteServer.Repository.Add_To_DataBase;

namespace SiteServer.Controllers.Details
{
    public class GOTYService : IGOTYService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IAdd_To_DataBase _add_To_DataBase;

        public GOTYService(IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository, IAdd_To_DataBase add_To_DataBase)
        {
            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
            _add_To_DataBase = add_To_DataBase;
        }

        public string[][] GetGamesGroupedByYearWithGotySign(int userId)
        {
            var groupedGames = _get_List_Repository.GetDictionaryGamesGroupedByYearWithGotySign(userId);
            string[][] array = new string[51][];
            for (int i = 1980; i <= 2030; i++)
                array[i - 1980] = groupedGames.ContainsKey(i) ? groupedGames[i] : Array.Empty<string>();
            return array;
        }

        public string[] GetGamesByYearWithGotySign(int userId, int choosed_year)
        {
            return _get_List_Repository.GetArrayGamesByYearWithGotySign(userId, choosed_year);
        }

        public void SetNewGotyStatusByGame(string key, string param, string user)
        {
            var game = _get_One_Repository.GetGameByName(key);
            if (game == null)
                throw new ArgumentException($"Game with name '{key}' not found.");

            if (!Enum.TryParse<GotyStatus>(param, true, out var status))
                throw new ArgumentException($"Invalid status: {param}");

            _add_To_DataBase.Add_To_gameOfTheYear(game.Id, Convert.ToInt32(user), (int)status);
        }
    }

    public enum GotyStatus
    {
        Green = 8,
        Yellow = 9,
        Red = 10
    }
}
