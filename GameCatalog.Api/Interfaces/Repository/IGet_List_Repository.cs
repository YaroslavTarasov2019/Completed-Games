using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IGet_List_Repository
    {
        List<CountryPublisherCount> GetCountriesWithPublishersCount(int minPublishers);
        List<CountryDeveloperCount> GetCountriesWithDevelopersCount(int minDevelopers);
        List<PlayerGradeCount> GetGradeWithGameCountByPlayer(int player);
        List<PlatformInfoCount> GetPlatformWithGameCountByPlayer();
        List<Game> GetTable_game();
        List<Language> GetTable_language();
        List<Shop> GetTable_shop();
        List<Currency> GetTable_currency();
        List<YearGameCount> GetOneDecadeWithGameCount(int decade);
        List<DecadeGameCount> GetDecadesWithGameCount();
        Task<List<Achievement>> GetAchievementsById_GameandPlayer_Async(int id_game, int player);
        Task<List<AchievementPercentInShop>> GetAchievementsinshopById_GameandPlayer_Async(int id_game, int player);
        Task<List<AchievementPercentInGame>> GetAchievementsingameById_GameandPlayer_Async(int id_game, int player);
        Task<List<AchievementHighDifficulty>> GetAchievementshighdifficultyById_GameandPlayer_Async(int id_game, int player);
        Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player);
        Task<List<string>> GetDevelopersById_Game_Async(int id_game);
        Task<List<string>> GetPublishersById_Game_Async(int id_game);
        Task<List<string>> GetLanguagesById_Game_Async(int id_game);
        Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId);
        string[] GetArrayGamesByYearWithGotySign(int userId, int choosed_year);
        Task<List<CatalogModel>> GetGamesWithDetailsAsync();
        Task<List<CatalogModel2>> GetGamesWithDetailsAsync(int userId);
        List<CompanyDto> GetListOfCompanies();
        List<PlatformDto> GetListOfPlatforms();
   //     List<ImageFile> GetListOfImageFile_StartWithValue_NameFile(int value);
        Task<List<CatalogModel>> GetReplayGames_Async(int player);
        Task<IEnumerable<Card>> GetCardsForChange_Async(int player);
        Task<IEnumerable<Card>> GetCardsForChange_Async(int player, int grade_Value);

        
        List<IDictionary<string, object>> Ownership_ModelRet();

        List<IDictionary<string, object>> Game_ModelRetCropped();
        List<IDictionary<string, object>> Own_ModelRetCropped();

        List<WishList> GetTable_Wishlist_ByPlayer(int player);
    }
}
