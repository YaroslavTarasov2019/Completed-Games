using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Repository;

public class Get_One_Repository(DBContext context) : IGet_One_Repository
{
    public string? GetNameOfSerieByID(int id)
    {
        return context.Serie.Where(e => e.ID == id).Select(e => e.Value).FirstOrDefault();
    }

    public int GetIdOfGameByName(string name)
    {
        return context.Game
            .Where(g => g.Name == name)
            .Select(e => e.Id)
            .FirstOrDefault();
    }

    public Game? GetGameByName(string name)
    {
        return context.Game
            .Where(g => g.Name == name)
            .FirstOrDefault();
    }

    public Task<Game?> FindById_Game_game_Async(int id_game)
    {
        return context.Game.FirstOrDefaultAsync(x => x.Id == id_game);
    }

    public Task<CountWalkthrough?> GetById_Game_countWalkthrough_Async(int id_game)
    {
        return context.CountWalkthrough.FirstOrDefaultAsync(x => x.Id_Game == id_game);
    }

    public Task<Grade?> GetById_GameandPlayer_grade_Async(int id_game, int player)
    {
        return context.Grade.FirstOrDefaultAsync(x => x.Id_Game == id_game && x.Player == player);
    }

    public Task<Player?> GetByNameandPassword_player_Async(string name, string password)
    {
        return context.Player.FirstOrDefaultAsync(x => x.Name == name && x.Password == password);
    }

    public WannaReplayGame? Get_wannaReplayGame_ById_GameandPlayerandStatus(int id_game, int player, string status)
    {
        return context.WannaReplayGame.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
    }

    public Grade? Get_grade_ById_GameandPlayer(int id_game, int player)
    {
        return context.Grade.Where(item => item.Id_Game == id_game && item.Player == player).FirstOrDefault();
    }

    public Task<Grade?> Get_grade_ById_GameandPlayer_Async(int id_game, int player)
    {
        return context.Grade.Where(item => item.Id_Game == id_game && item.Player == player).FirstOrDefaultAsync();
    }

    public CountWalkthrough? Get_countWalkthrough_ById_Game(int id_game, int UserId)
    {
        return context.CountWalkthrough
            .Where(cw => cw.Id_Game == id_game
                    && cw.Type == "SINGLE"
                    && context.CountPlayer.Any(cp => cp.CountId == cw.Id
                                                    && cp.Player == UserId))
            .FirstOrDefault();
    }

    public CountWalkthrough? GetWalkthrough(
        int gameId,
        string type,
        List<int> players)
    {
        var sortedPlayers = players
            .Distinct()
            .OrderBy(p => p)
            .ToList();

        var walkthroughs = context.CountWalkthrough
            .Where(cw => cw.Id_Game == gameId && cw.Type == type)
            .ToList();

        if (walkthroughs.Count == 0)
            return null;

        var walkthroughIds = walkthroughs
            .Select(cw => cw.Id)
            .ToList();

        var playersByCountId = context.CountPlayer
            .Where(cp => walkthroughIds.Contains(cp.CountId))
            .ToList()
            .ToLookup(cp => cp.CountId, cp => cp.Player);

        return walkthroughs.FirstOrDefault(cw =>
            playersByCountId[cw.Id]
                .OrderBy(p => p)
                .SequenceEqual(sortedPlayers)
        );
    }

    public DLC? Get_dlc_ByDLC_Id(int dlc_id)
    {
        return context.DLC.Where(item => item.Id == dlc_id).FirstOrDefault();
    }

    public WishList? Get_wishList_ById_GameandPlayerandStatus(int id_game, int player, string status)
    {
        return context.WishList.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
    }

    public CommentForGame? Get_commentforgame_ById_GameandPlayer(int id_game, int player)
    {
        return context.CommentForGame
            .Where(item => item.GameId == id_game && item.Player == player)
            .OrderByDescending(item => item.ID)
            .FirstOrDefault();
    }


    // Move to new file
    public async Task Fire_games_from_group(int id_group)
    {
        List<CustomRatingGroupListGame>? group = await context.CustomRatingGroupListGame
            .Where(u => u.CustomRatingGroupId == id_group)
            .ToListAsync();

        if (group == null)
            return; // или throw

        context.RemoveRange(group);

        await context.SaveChangesAsync();
    }

    public async Task Delete_Group(int id_group)
    {
        CustomRatingGroup? group = await context.CustomRatingGroup
            .Where(u => u.ID == id_group)
            .FirstOrDefaultAsync();

        if (group == null)
            return; // или throw

        context.Remove(group);

        await context.SaveChangesAsync();
    }
}
