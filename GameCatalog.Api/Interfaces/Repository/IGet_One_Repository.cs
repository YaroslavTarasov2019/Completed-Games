using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IGet_One_Repository
    {
        string? GetNameOfSerieByID(int id);
        int GetIdOfGameByName(string name);
        Game? GetGameByName(string name);
        Task<Game?> FindById_Game_game_Async(int id_game);
        Task<CountWalkthrough?> GetById_Game_countWalkthrough_Async(int id_game);
        Task<Grade?> GetById_GameandPlayer_grade_Async(int id_game, int player);
        WannaReplayGame? Get_wannaReplayGame_ById_GameandPlayerandStatus(int id_game, int player, string status);
        Grade? Get_grade_ById_GameandPlayer(int id_game, int player);
        Task<Grade?> Get_grade_ById_GameandPlayer_Async(int id_game, int player);
        CountWalkthrough? Get_countWalkthrough_ById_Game(int id_game, int UserId);
        DLC? Get_dlc_ByDLC_Id(int dlc_id);
        WishList? Get_wishList_ById_GameandPlayerandStatus(int id_game, int player, string status);
        Task<List<GameWithPlatform>> GetById_Game_gameplatform_and_platform_Async(int id_game);
        CommentForGame? Get_commentforgame_ById_GameandPlayer(int id_game, int player);

        Task<Player?> GetByNameandPassword_player_Async(string name, string password);

        Task Fire_games_from_group(int id_group);
        Task Delete_Group(int id_group);
    }
}
