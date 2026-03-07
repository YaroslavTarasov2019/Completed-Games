using Microsoft.AspNetCore.Mvc;
using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Interfaces.Repository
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
        List<PlatformDto> GetListOfPlatforms();
        List<ImageFile> GetListOfImageFile_StartWithValue_NameFile(int value);
        Task<List<CatalogModel>> GetReplayGames_Async(int player);
        Task<IEnumerable<Card>> GetCardsForChange_Async(int player);

        List<IDictionary<string, object>> ListGame_ModelRet();
        List<IDictionary<string, object>> Country_ModelRet();
        List<IDictionary<string, object>> DeveloperAndPublisher_ModelRet();
        List<IDictionary<string, object>> DLC_ModelRet();
        List<IDictionary<string, object>> GamePlatform_ModelRet();
        List<IDictionary<string, object>> Own_ModelRet();
        List<IDictionary<string, object>> OwnListGame_ModelRet();
        List<IDictionary<string, object>> Platform_ModelRet();
        List<IDictionary<string, object>> Setting_ModelRet();
        List<IDictionary<string, object>> Comment_ModelRet();
        List<IDictionary<string, object>> Language_ModelRet();
        List<IDictionary<string, object>> Company_ModelRet();
        List<IDictionary<string, object>> GameLanguage_ModelRet();
        List<IDictionary<string, object>> Grade_ModelRet();
        List<IDictionary<string, object>> CountWalktrough_ModelRet();
        List<IDictionary<string, object>> Serie_ModelRet();
        List<IDictionary<string, object>> ImportantWord_ModelRet();
        List<IDictionary<string, object>> Abbreviation_ModelRet();
        List<IDictionary<string, object>> Achievement_ModelRet();
        List<IDictionary<string, object>> Wishlist_ModelRet();
        List<IDictionary<string, object>> Ownership_ModelRet();
        List<IDictionary<string, object>> CustomGroup_ModelRet();
        List<IDictionary<string, object>> CustomGroupListGameTierList_ModelRet();
        List<IDictionary<string, object>> CustomRatingGroup_ModelRet();
        List<IDictionary<string, object>> CustomRatingGroupListGame_ModelRet();
        List<IDictionary<string, object>> GameOfTheYear_ModelRet();
        List<IDictionary<string, object>> GameTag_ModelRet();
        List<IDictionary<string, object>> ImageFile_ModelRet();
        List<IDictionary<string, object>> Note_ModelRet();
        List<IDictionary<string, object>> ReleaseDate_ModelRet();
        List<IDictionary<string, object>> Tag_ModelRet();
        List<IDictionary<string, object>> WannaReplayGame_ModelRet();

        List<IDictionary<string, object>> ListGame_ModelRetCropped();
        List<IDictionary<string, object>> Own_ModelRetCropped();

        List<WishList> GetTable_Wishlist_ByPlayer(int player);
    }
}
