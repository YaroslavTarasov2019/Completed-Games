namespace SiteServer.Repository.Get_List_Repository
{
    public interface IGet_Count_Repository
    {
        int GetCountGamesForGradeByPlayer(int player);
        int GetGameCountForDecade(int decade);
        int GetCount_serie();
        int GetCount_gamelanguage_ByOneLanguage(int language_id);
    }
}
