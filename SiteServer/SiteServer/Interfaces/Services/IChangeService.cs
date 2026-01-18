using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface IChangeService
    {
        Task<IEnumerable<Card>> GetCards(int UserId);
        Task UpdateCardsAsync(List<Card> cards);

        Task CreateGroup(GetGroupGames request);
    }
}
