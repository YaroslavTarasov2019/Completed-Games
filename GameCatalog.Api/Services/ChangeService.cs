using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services
{
    public class ChangeService : IChangeService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IUpdate_Many_Repository _update_Many_Repository;
        private readonly IUpdate_Repository _update_Repository;
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_One_Repository _get_One_Repository;

        public ChangeService(IGet_List_Repository get_List_Repository, IUpdate_Many_Repository update_Many_Repository, IUpdate_Repository update_Repository, IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository)
        {
            _get_List_Repository = get_List_Repository;
            _update_Many_Repository = update_Many_Repository;
            _update_Repository = update_Repository;
            _add_To_DataBase = add_To_DataBase;
            _get_One_Repository = get_One_Repository;
        }

        public async Task<IEnumerable<Card>> GetCards(int UserId)
        {
            return await _get_List_Repository.GetCardsForChange_Async(UserId);
        }

        public async Task<IEnumerable<Card>> GetCards(int UserId, int Grade)
        {
            return await _get_List_Repository.GetCardsForChange_Async(UserId, Grade);
        }

        public Task CreateGroup(GetGroupGames request)
        {
            Grade g = _get_One_Repository.Get_grade_ById_GameandPlayer(request.GamesId[0], request.UserId);

            int id = _add_To_DataBase.Add_To_customRatingGroup_withReturnId(request.GroupName, request.UserId, g.Grade_Value);

            foreach (var gameId in request.GamesId)
            {
                _add_To_DataBase.Add_To_customRatingGroupListGame(gameId, id);
            }

            return Task.CompletedTask;
        }

        public async Task DeleteGroup(GroupIDRequest request)
        {
            await _get_One_Repository.Fire_games_from_group(request.GroupId);
            await _get_One_Repository.Delete_Group(request.GroupId);  
        }

        public async Task UpdateCardsAsync(List<Card> cards)
        {
            if (cards == null || cards.Count == 0)
                throw new ArgumentException("No cards provided.");
            await _update_Many_Repository.Update_Many_grade_async(cards);
        }

        public async Task UpdateCardAsync(CardData card)
        {
            if (card == null)
                throw new ArgumentException("No card provided.");
            if (card.Old_Grade == card.New_Grade)
                throw new ArgumentException("No card provided.");
            Grade old_data = await _get_One_Repository.Get_grade_ById_GameandPlayer_Async(card.Id_Game, card.Player_Id);
            await _update_Repository.Update_grade_ByGrade_Value_Async(old_data, card.New_Grade);
        }
    }
}
