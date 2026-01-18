using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface IHomeService
    {
        Task<GameDetailsSmallDto?> GetGameDetailsSmallAsync(int id);
        Task<List<WishlistData>> GetGamesinWishList(GetUserIDRequest request);
        int AmountofDiffGames();

    }
}
