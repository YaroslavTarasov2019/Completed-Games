using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Repository.Get_List_Repository
{
    public interface IGet_List_Repository
    {
        List<CountryPublisherCount> GetCountriesWithPublishersCount(int minPublishers);
        List<CountryDeveloperCount> GetCountriesWithDevelopersCount(int minDevelopers);
        List<PlayerGradeCount> GetGradeWithGameCountByPlayer(int player);
        List<PlatformInfoCount> GetPlatformWithGameCountByPlayer();
        List<ListGame> GetTable_listgame();
        List<Language> GetTable_language();
        List<YearGameCount> GetOneDecadeWithGameCount(int decade);
        List<DecadeGameCount> GetDecadesWithGameCount();
        Task<List<Achievement>> GetAchievementsById_GameandPlayer_Async(int id_game, int player);
        Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player);
        Task<List<string>> GetDevelopersById_Game_Async(int id_game);
        Task<List<string>> GetPublishersById_Game_Async(int id_game);
        Task<List<string>> GetLanguagesById_Game_Async(int id_game);
        Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId);
        string[] GetArrayGamesByYearWithGotySign(int userId, int choosed_year);
        Task<List<CatalogModel>> GetGamesWithDetailsAsync();
        List<CompanyDto> GetListOfCompanies();
    }
}
