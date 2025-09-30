using Microsoft.EntityFrameworkCore;
using SiteServer.Contexts;
using SiteServer.DataBaseModel;

namespace SiteServer.Repository.Get_One_Repository
{
    public class Get_One_Repository : IGet_One_Repository
    {
        private readonly DBContext _context;

        public Get_One_Repository(DBContext context)
        {
            _context = context;
        }

        public string GetNameOfSerieByID(int id)
        {
            return _context.serie.Where(e => e.ID == id).Select(e => e.Value).FirstOrDefault();
        }

        public int GetIdOfGameByName(string name)
        {
            return _context.listgame
                .Where(g => g.Name == name)
                .Select(e => e.Id)
                .FirstOrDefault();
        }

        public ListGame GetGameByName(string name)
        {
            return _context.listgame
                .Where(g => g.Name == name)
                .FirstOrDefault();
        }

        public async Task<ListGame> FindById_Game_listgame_Async(int id_game)
        {
            return await _context.listgame.FindAsync(id_game);
        }

        public async Task<CountWalkthrough> GetById_Game_countWalkthrough_Async(int id_game)
        {
            return await _context.countWalkthrough.FirstOrDefaultAsync(x => x.Id_Game == id_game);
        }

        public async Task<Grade> GetById_GameandPlayer_grade_Async(int id_game, int player)
        {
            return await _context.grade.FirstOrDefaultAsync(x => x.Id_Game == id_game && x.Player == player);
        }

        public WannaReplayGame Get_wannaReplayGame_ById_GameandPlayerandStatus(int id_game, int player, string status)
        {
            return _context.wannaReplayGame.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
        }

        public Grade Get_grade_ById_GameandPlayer(int id_game, int player)
        {
            return _context.grade.Where(item => item.Id_Game == id_game && item.Player == player).FirstOrDefault();
        }

        public CountWalkthrough Get_countWalkthrough_ById_Game(int id_game)
        {
            return _context.countWalkthrough.Where(item => item.Id_Game == id_game).FirstOrDefault();
        }

        public WishList Get_wishList_ById_GameandPlayer(int id_game, int player, string status)
        {
            return _context.wishList.Where(item => item.Id_Game == id_game && item.Player == player && item.Status == status).FirstOrDefault();
        }
    }
}
