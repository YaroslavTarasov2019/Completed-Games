using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IChangeService
    {
        Task<IEnumerable<Card>> GetCards(int UserId);
        Task<IEnumerable<Card>> GetCards(int UserId, int Grade);
        Task UpdateCardsAsync(List<Card> cards);
        Task UpdateCardAsync(CardData card);

        Task CreateGroup(GetGroupGames request);
        Task DeleteGroup(GroupIDRequest request);
    }
}
