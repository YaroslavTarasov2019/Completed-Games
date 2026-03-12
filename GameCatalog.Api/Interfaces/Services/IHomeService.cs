using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IHomeService
    {
        Task<GameDetailsSmallDto?> GetGameDetailsSmallAsync(int id);
        Task<List<WishlistData>> GetGamesinWishList(GetUserIDRequest request);
        int AmountofDiffGames();

    }
}
