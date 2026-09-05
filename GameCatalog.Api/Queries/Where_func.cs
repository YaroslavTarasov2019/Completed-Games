using System.Numerics;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Queries
{
    public class Where_func: IWhere_func
    {
        private readonly DBContext _context;

        public Where_func(DBContext context)
        {
            _context = context;
        }

        public IQueryable<WishList> FilterWishListByPlayer(IQueryable<WishList> query, int player)
        {
            return query.Where(e => e.Player == player);
        }
        
        public IQueryable<Grade> FilterGradeByPlayer(IQueryable<Grade> query, int player)
        {
            return query.Where(x => x.Player == player);
        }

        public IQueryable<Game> FilterListGameByDecade(IQueryable<Game> query, int decade)
        {
            return query.Where(game => decade - 9 <= game.Year && game.Year <= decade);
        }

        public IQueryable<DLC> FilterDLCById_GameandPlayer(IQueryable<DLC> query, int id_game, int player)
        {
            return query.Where(x => x.Id_Game == id_game && x.Player == player);
        }

        public IQueryable<Achievement> FilterAchievementById_GameandPlayer(IQueryable<Achievement> query, int id_game, int player)
        {
            return query.Where(x => x.Id_Game == id_game && x.Player == player);
        }

        public IQueryable<AchievementPercentInShop> FilterAchievementinshopById_GameandPlayer(IQueryable<AchievementPercentInShop> query, int id_game, int player)
        {
            return query.Where(x => x.GameId == id_game && x.PlayerId == player);
        }

        public IQueryable<AchievementPercentInGame> FilterAchievementingameById_GameandPlayer(IQueryable<AchievementPercentInGame> query, int id_game, int player)
        {
            return query.Where(x => x.GameId == id_game && x.Player == player);
        }

        public IQueryable<AchievementHighDifficulty> FilterAchievementshighdifficultyById_GameandPlayer(IQueryable<AchievementHighDifficulty> query, int id_game, int player)
        {
            return query.Where(x => x.GameId == id_game && x.Player == player);
        }


        public IQueryable<Game> FilterListGameByPlayerandOpenStatusForReplay(IQueryable<Game> query, int player)
        {
            return query.Where(g =>
                _context.grade.Any(gr =>
                    gr.Id_Game == g.Id &&
                    gr.Player == player &&
                    gr.Grade_Value > 0
                )
                &&
                _context.WannaReplayGame.Any(w =>
                    w.Id_Game == g.Id &&
                    w.Player == player &&
                    w.Status == "OPEN"
                )
            );
        }

        public IQueryable<CountryDeveloperPublisher> FilterCountryDeveloperPublisherByDeveloperPublisherType(IQueryable<CountryDeveloperPublisher> query)
        {
            return query.Where(x => x.DeveloperPublisher.Type == 2);
        }

        public IQueryable<CountryDeveloperCount> FilterCountryDeveloperCountByDeveloperCount(IQueryable<CountryDeveloperCount> query, int minDevelopers)
        {
            return query.Where(x => x.DeveloperCount >= minDevelopers);
        }

        public IQueryable<GameLanguage> FilterGameLanguageByGame_ID(IQueryable<GameLanguage> query, int id_game)
        {
            return query.Where(dp => dp.Game_ID == id_game);
        }

        public IQueryable<DeveloperAndPublisher> FilterDeveloperAndPublisherById_GameandType(IQueryable<DeveloperAndPublisher> query, int id_game, int type)
        {
            return query.Where(dp => dp.Id_Game == id_game && dp.Type == type);
        }

        public IQueryable<GameGradeGotyDto> FilterGameGradeGotyDtoByTwoYear(IQueryable<GameGradeGotyDto> query)
        {
            return query.Where(g => g.Year >= 1980 && g.Year <= 2030);
        }

        public IQueryable<GameGradeGotyDto> FilterGameGradeGotyDtoByOneYear(IQueryable<GameGradeGotyDto> query, int choosed_year)
        {
            return query.Where(g => g.Year == choosed_year);
        }

    }
}
