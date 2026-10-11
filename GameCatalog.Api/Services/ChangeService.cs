using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services;

public class ChangeService(
    IGet_List_Repository get_List_Repository,
    IUpdate_Many_Repository update_Many_Repository,
    IUpdate_Repository update_Repository,
    IAdd_To_DataBase add_To_DataBase,
    IGet_One_Repository get_One_Repository
    ) : IChangeService
{
    public Task<IEnumerable<Card>> GetCards(int UserId)
    {
        return get_List_Repository.GetCardsForChange_Async(UserId);
    }

    public Task<IEnumerable<Card>> GetCards(int UserId, int Grade)
    {
        return get_List_Repository.GetCardsForChange_Async(UserId, Grade);
    }

    public Task CreateGroup(GetGroupGames request)
    {
        Grade? g = get_One_Repository.Get_grade_ById_GameandPlayer(request.GamesId[0], request.UserId) ?? throw new ArgumentException("No card provided.");
        int id = add_To_DataBase.Add_To_customRatingGroup_withReturnId(request.GroupName, request.UserId, g.Grade_Value);
        foreach (int gameId in request.GamesId)
            add_To_DataBase.Add_To_customRatingGroupListGame(gameId, id);
        return Task.CompletedTask;
    }

    public async Task DeleteGroup(GroupIDRequest request)
    {
        await get_One_Repository.Fire_games_from_group(request.GroupId);
        await get_One_Repository.Delete_Group(request.GroupId);
    }

    public async Task UpdateCardsAsync(List<Card> cards)
    {
        if (cards == null || cards.Count == 0)
            throw new ArgumentException("No cards provided.");
        await update_Many_Repository.Update_Many_grade_async(cards);
    }

    public async Task UpdateCardAsync(CardData card)
    {
        if (card == null)
            throw new ArgumentException("No card provided.");
        if (card.Old_Grade == card.New_Grade)
            throw new ArgumentException("No card provided.");
        Grade? old_data = await get_One_Repository.Get_grade_ById_GameandPlayer_Async(card.Id_Game, card.Player_Id) ?? throw new ArgumentException("No card provided.");
        await update_Repository.Update_grade_ByGrade_Value_Async(old_data, card.New_Grade);
    }
}
