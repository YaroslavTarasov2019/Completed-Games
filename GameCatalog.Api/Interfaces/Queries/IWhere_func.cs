using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Queries
{
    public interface IWhere_func
    {
        IQueryable<WishList> FilterWishListByPlayer(IQueryable<WishList> query, int player);
        IQueryable<Grade> FilterGradeByPlayer(IQueryable<Grade> query, int player);

        IQueryable<Game> FilterListGameByDecade(IQueryable<Game> query, int decade);

        IQueryable<DLC> FilterDLCById_GameandPlayer(IQueryable<DLC> query, int id_game, int player);

        IQueryable<Achievement> FilterAchievementById_GameandPlayer(IQueryable<Achievement> query, int id_game, int player);
        IQueryable<AchievementPercentInShop> FilterAchievementinshopById_GameandPlayer(IQueryable<AchievementPercentInShop> query, int id_game, int player);
        IQueryable<AchievementPercentInGame> FilterAchievementingameById_GameandPlayer(IQueryable<AchievementPercentInGame> query, int id_game, int player);
        IQueryable<AchievementHighDifficulty> FilterAchievementshighdifficultyById_GameandPlayer(IQueryable<AchievementHighDifficulty> query, int id_game, int player);

        IQueryable<Game> FilterListGameByPlayerandOpenStatusForReplay(IQueryable<Game> query, int player);

        IQueryable<CountryDeveloperPublisher> FilterCountryDeveloperPublisherByDeveloperPublisherType(IQueryable<CountryDeveloperPublisher> query);
        IQueryable<CountryDeveloperCount> FilterCountryDeveloperCountByDeveloperCount(IQueryable<CountryDeveloperCount> query, int minDevelopers);

        IQueryable<GameLanguage> FilterGameLanguageByGame_ID(IQueryable<GameLanguage> query, int id_game);

        IQueryable<DeveloperAndPublisher> FilterDeveloperAndPublisherById_GameandType(IQueryable<DeveloperAndPublisher> query, int id_game, int type);

        IQueryable<GameGradeGotyDto> FilterGameGradeGotyDtoByTwoYear(IQueryable<GameGradeGotyDto> query);

        IQueryable<GameGradeGotyDto> FilterGameGradeGotyDtoByOneYear(IQueryable<GameGradeGotyDto> query, int choosed_year);
    }
}
