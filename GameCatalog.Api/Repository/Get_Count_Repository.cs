using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Numerics;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository
{
    public class Get_Count_Repository : IGet_Count_Repository
    {
        private readonly DBContext _context;

        public Get_Count_Repository(DBContext context)
        {
            _context = context;
        }

        public int GetCountGamesForGradeByPlayer(int player)
        {
            return _context.grade.Count(game => game.Grade_Value != 0 && game.Player == player);
        }

        public int GetGameCountForDecade(int decade)
        {
            return _context.listgame.Count(game => game.Year >= decade - 9 && game.Year <= decade);
        }

        public int GetCount_serie()
        {
            return _context.serie.Count();
        }

        public int GetCount_gamelanguage_ByOneLanguage(int language_id)
        {
            return _context.gamelanguage.Where(l => l.Language_Id == language_id).Count();
        }

        public int GetCount_own_ByPlayer(int userId)
        {
            return _context.own.Where(p => p.Player == userId).Count();
        }

        public int GetCount_own_ByPlayerandShop(int userId, int shop)
        {
            return _context.own.Where(p => p.Player == userId && p.Shop == shop).Count();
        }

        public int GetCountDoneDifferentGamesByPlayer(int player)
        {
            return _context.grade.Count(game => game.Player == player && game.Grade_Value > 0);
        }
        
        public int GetCountDoneDifferentGamesByAllPlayers()
        {
            return _context.grade.GroupBy(x => x.Id_Game).Count(g => g.Any(x => x.Grade_Value != 0));
        }

        public int GetGameCount()
        {
            return _context.listgame.Count();
        }
    }
}
