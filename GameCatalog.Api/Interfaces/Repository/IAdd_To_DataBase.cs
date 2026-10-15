using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IAdd_To_DataBase
    {
        void Add<TEntity>(TEntity entity) where TEntity : class;
        void Add_To(TableRow model);
        void Add_To_commentforgame(int id_game, int player, string text, DateTime created_at, DateTime updated_at);
        CountWalkthrough Add_To_countWalkthrough_with_return(int gameId, int value, string type);
        void Add_To_countPlayer(int id_count, int player);
        void Add_To_gameOfTheYear(int id_game, int player, int status);
        void Add_To_wannaReplayGame(int id_game, int player, string status);
        void Add_To_wishList(int id_game, int player, string status);
        void Add_To_customRatingGroup(string name, int player, int gradeOfGroup);
        int Add_To_customRatingGroup_withReturnId(string name, int player, int gradeOfGroup);
        void Add_To_customRatingGroupListGame(int gameId, int customRatingGroupId);
        int Add_To_own_With_return(string game, int shop, double price, string date, int player, int currency);
        void Add_To_news(DateTime date, int player, string text);
        Task Add_To_own_and_ownlistgame(string name, int shopId, double price, string date, int playerId, int currencyId, int id_game, int typeId);
    }
}
