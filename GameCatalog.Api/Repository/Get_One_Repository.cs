using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Repository
{
    public class Get_One_Repository : IGet_One_Repository
    {
        private readonly DBContext _context;

        public Get_One_Repository(DBContext context)
        {
            _context = context;
        }

        public string? GetNameOfSerieByID(int id)
        {
            return _context.Serie.Where(e => e.ID == id).Select(e => e.Value).FirstOrDefault();
        }

        public int GetIdOfGameByName(string name)
        {
            return _context.Game
                .Where(g => g.Name == name)
                .Select(e => e.Id)
                .FirstOrDefault();
        }

        public Game? GetGameByName(string name)
        {
            return _context.Game
                .Where(g => g.Name == name)
                .FirstOrDefault();
        }

        public async Task<Game>? FindById_Game_game_Async(int id_game)
        {
            return await _context.Game.FindAsync(id_game);
        }

        public async Task<CountWalkthrough>? GetById_Game_countWalkthrough_Async(int id_game)
        {
            return await _context.CountWalkthrough.FirstOrDefaultAsync(x => x.Id_Game == id_game);
        }

        public async Task<Grade>? GetById_GameandPlayer_grade_Async(int id_game, int player)
        {
            return await _context.grade.FirstOrDefaultAsync(x => x.Id_Game == id_game && x.Player == player);
        }

        public async Task<Player>? GetByNameandPassword_player_Async(string name, string password)
        {
            return await _context.Player.FirstOrDefaultAsync(x => x.Name == name && x.Password == password);
        }

        public WannaReplayGame Get_wannaReplayGame_ById_GameandPlayerandStatus(int id_game, int player, string status)
        {
            return _context.WannaReplayGame.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
        }

        public Grade? Get_grade_ById_GameandPlayer(int id_game, int player)
        {
            return _context.grade.Where(item => item.Id_Game == id_game && item.Player == player).FirstOrDefault();
        }

        public async Task<Grade>? Get_grade_ById_GameandPlayer_Async(int id_game, int player)
        {
            return await _context.grade.Where(item => item.Id_Game == id_game && item.Player == player).FirstOrDefaultAsync();
        }

        public CountWalkthrough? Get_countWalkthrough_ById_Game(int id_game, int UserId)
        {
            return _context.CountWalkthrough
                .Where(cw => cw.Id_Game == id_game 
                        && cw.Type == "SINGLE"
                        && _context.CountPlayer.Any(cp => cp.CountId == cw.Id 
                                                        && cp.Player == UserId))
                .FirstOrDefault();
        }

        public DLC? Get_dlc_ByDLC_Id(int dlc_id)
        {
            return _context.dlc.Where(item => item.Id == dlc_id).FirstOrDefault();
        }
        
        public WishList? Get_wishList_ById_GameandPlayerandStatus(int id_game, int player, string status)
        {
            return _context.WishList.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
        }

        public CommentForGame? Get_commentforgame_ById_GameandPlayer(int id_game, int player)
        {
            return _context.CommentForGame
                .Where(item => item.GameId == id_game && item.Player == player)
                .OrderByDescending(item => item.ID)
                .FirstOrDefault();
        }

        public async Task<List<GameWithPlatform>> GetById_Game_gameplatform_and_platform_Async(int id_game)
        {
            var query = from gp in _context.gameplatform
                        join p in _context.platform on gp.Platform equals p.ID
                        where gp.Id_Game == id_game
                        select new GameWithPlatform
                        {
                            GameId = gp.Id_Game,
                            Device = p.Device,
                            Emulator = p.Emulator,
                            Version = p.Version
                            
                        };
            return await query.ToListAsync();
        }







        // Move to new file
        public async Task Fire_games_from_group(int id_group)
        {
            var group = await _context.CustomRatingGroupListGame
                .Where(u => u.CustomRatingGroupId == id_group)
                .ToListAsync();

            if (group == null)
                return; // или throw

            _context.RemoveRange(group);

            await _context.SaveChangesAsync();
        }

        public async Task Delete_Group(int id_group)
        {
            var group = await _context.CustomRatingGroup
                .Where(u => u.ID == id_group)
                .FirstOrDefaultAsync();

            if (group == null)
                return; // или throw

            _context.Remove(group);

            await _context.SaveChangesAsync();
        }
    }
}
