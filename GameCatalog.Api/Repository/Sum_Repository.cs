using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository
{
    public class Sum_Repository : ISum_Repository
    {
        private readonly DBContext _context;

        public Sum_Repository(DBContext context)
        {
            _context = context;
        }

        public double Sum_own_price_ByPlayer(int playerId)
        {
            return _context.own.Where(p => p.Player == playerId).Sum(u => u.Price);
        }

        public double Sum_own_price_ByPlayerandShop(int userId, int shop)
        {
            return _context.own.Where(p => p.Player == userId && p.Shop == shop).Sum(u => u.Price);
        }

        public int Sum_walkthrough_count()
        {
            return _context.countWalkthrough.Sum(u => u.Value);
        }

        public int Sum_ById_Game_countWalkthrough(int id_game)
        {
            return _context.countWalkthrough.Where(x => x.Id_Game == id_game).Sum(u => u.Value);
        }

    }
}
