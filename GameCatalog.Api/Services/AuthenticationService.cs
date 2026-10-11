using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model.Authentication;

namespace GameCatalog.Api.Services;

public class AuthenticationService(IGet_One_Repository get_One_Repository, ICurrencyService currencyService) : IAuthenticationService
{
    public async Task<Player?> Login(UserLoginData model)
    {
        await currencyService.Update_currencies();
        return await get_One_Repository.GetByNameandPassword_player_Async(model.Name, model.Password);
    }
}
