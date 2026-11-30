using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services;

public interface IDetailsService
{
    void AddDeveloperToGame(SubmitDeveloperDto data);
    void AddPublisherToGame(SubmitPublisherDto data);
    Task<GameDetailsDto?> GetGameDetailsAsync(int id, int userId);
    Task<int?> GetGradeAsync(int id, int userId);
    void SubmitNewLanguage(SubmitLanguageDto data);
    void SubmitNewPlatform(SubmitPlatformDto data, int userId);
    Task SubmitNewOwn(SubmitOwnDto data, int userId);
    void SubmitNewDLC(SubmitDLCDto data, int userId);
    void SubmitNewAchievement(SubmitAchievementDto data, int userId);
    void SubmitNewAchievementInShop(SubmitAchievementInShopDto data, int userId);
    void SubmitNewAchievementInGame(SubmitAchievementInGameDto data, int userId);
    void SubmitNewAchievementHighDifficulty(SubmitAchievementHighDifficultyDto data, int userId);
    void SubmitNewCommentForGame(SubmitCommentForGameDto data);
    List<CompanyDto> GetListOfCompanies();
    List<PlatformDto> GetListOfPlatforms();
    List<ShopDto> GetListOfShops();
    void Add_To_wannaReplayGame(int id, int player);
    void Remove_From_wannaReplayGame(int id, int player);
    void Remove_From_wishList(int id, int player);
    void Add_To_wishList(int id, int player);
    string GetCommentForGameByGameIdandUserId(int GameId, int UserId);
    WannaReplayGame? GetOne_wannaReplayGame_ById_GameandPlayer(int id_game, int player);
    Grade? GetOne_grade_ById_GameandPlayer(int id_game, int player);
    CountWalkthrough? GetOne_countWalkthrough_ById_Game(int id_game, int UserId);
    void Add_To_countWalkthrough_and_To_countPlayer(int GameId, int UserId);
    DLC? GetOne_dlc_ByDLC_Id(int dlc_id);
    WishList? GetOne_wishList_ById_GameandPlayer(int id_game, int player);
    void Update_grade_Grade_Value(Grade grade, int grade_value);
    void Update_countWalkthrough_Value(CountWalkthrough countWalkthrough, int newValue);
    void Update_dlc_Count(DLC dlc, int newValue);
    void Add_grade(int game_id, int grade, int playerId);
    void Add_string_to_news_now_changed_grade(int game_id, int grade, int playerId);
    void Add_string_to_news_now_increase_count(int game_id, int playerId, int new_value);
    Task RemoveAchievementsInShop(ValueDto data);
    Task RemoveDeveloper(ValueDto data);
    Task RemovePublisher(ValueDto data);
    Task RemoveLanguage(ValueDto data);
    Task RemovePlatform(ValueDto data);
    Task RemoveAchievements(ValueDto data);
    Task RemoveAchievementsInGame(ValueDto data);
    Task RemoveAchievementsHighDifficulty(ValueDto data);
    Task RemoveDLC(ValueDto data);
    CountWalkthrough? GetWalkthrough(int gameId, string type, List<int> players);
    void AddWalkthrough(int gameId, string type, List<int> players);
}
