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
        Task<List<AchievementPercentInShopWithShopName>> GetAchievementsinshopById_GameandPlayer_Async(int id_game, int player);
        Task<List<AchievementPercentInGame>> GetAchievementsingameById_GameandPlayer_Async(int id_game, int player);
        Task<List<AchievementHighDifficulty>> GetAchievementshighdifficultyById_GameandPlayer_Async(int id_game, int player);
        Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player);
        Task<List<IdAndValue>> GetDevelopersById_Game_Async(int id_game);
        Task<List<IdAndValue>> GetPublishersById_Game_Async(int id_game);
        Task<List<IdAndValue>> GetLanguagesById_Game_Async(int id_game);
        Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId);
        string[] GetArrayGamesByYearWithGotySign(int userId, int choosed_year);
        Task<List<CatalogModel>> GetGamesWithDetailsAsync();
        Task<List<CatalogModel>> GetGamesWithDetailsAsync(int userId);
        Task<List<CatalogModel2>> GetGamesWithDetailsAsyncNew(int userId);
        List<CompanyDto> GetListOfCompanies();
        List<PlatformDto> GetListOfPlatforms();
        List<ShopDto> GetListOfShops();
   //     List<ImageFile> GetListOfImageFile_StartWithValue_NameFile(int value);
        Task<List<CatalogModel>> GetReplayGames_Async(int player);
        Task<IEnumerable<Card>> GetCardsForChange_Async(int player);
        Task<IEnumerable<Card>> GetCardsForChange_Async(int player, int grade_Value);
        List<GameShopInfo> Ownership_ModelRet();
        List<IDictionary<string, object>> Game_ModelRetCropped();
        List<IDictionary<string, object>> Own_ModelRetCropped();
        List<WishList> GetTable_Wishlist_ByPlayer(int player);
        Task<List<GameWithPlatform>> GetById_Game_gameplatform_and_platform_and_Player_Async(int id_game, int userId);
        Task<List<OwnDetails>> GetByGameId_and_UserId_owngame_and_own_Async(int id_game, int userId);
        Task<List<WalkthroughStatsDto>> GetWalkthroughStatsAsync(int gameId);
        List<PlatformInfoCount> GetPlatformWithGameCountByPlayerByDeviceType();
    }
}
