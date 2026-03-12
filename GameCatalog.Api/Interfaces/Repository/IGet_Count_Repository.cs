namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IGet_Count_Repository
    {
        int GetCountGamesForGradeByPlayer(int player);
        int GetGameCountForDecade(int decade);
        int GetCount_serie();
        int GetCount_gamelanguage_ByOneLanguage(int language_id);
        int GetCount_own_ByPlayer(int userId);
        int GetCount_own_ByPlayerandShop(int userId, int shop);
        int GetCountDoneDifferentGamesByPlayer(int player);
        int GetCountDoneDifferentGamesByAllPlayers();
        int GetGameCount();
    }
}
