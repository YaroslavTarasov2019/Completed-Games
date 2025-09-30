using SiteServer.DataBaseModel;

namespace SiteServer.Repository.Get_One_Repository
{
    public interface IGet_One_Repository
    {
        string GetNameOfSerieByID(int id);
        int GetIdOfGameByName(string name);
        ListGame GetGameByName(string name);
        Task<ListGame> FindById_Game_listgame_Async(int id_game);
        Task<CountWalkthrough> GetById_Game_countWalkthrough_Async(int id_game);
        Task<Grade> GetById_GameandPlayer_grade_Async(int id_game, int player);
        WannaReplayGame Get_wannaReplayGame_ById_GameandPlayerandStatus(int id_game, int player, string status);
        Grade Get_grade_ById_GameandPlayer(int id_game, int player);
        CountWalkthrough Get_countWalkthrough_ById_Game(int id_game);
        WishList Get_wishList_ById_GameandPlayer(int id_game, int player, string status);
    }
}
