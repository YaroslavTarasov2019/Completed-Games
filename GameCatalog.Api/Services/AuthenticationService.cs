using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model.Authentication;
using GameCatalog.Api.Repository;

namespace GameCatalog.Api.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        //      private readonly PasswordHasher<UserData> _passwordHasher = new();
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly ICurrencyService _currencyService;

        public AuthenticationService(IGet_One_Repository get_One_Repository, ICurrencyService currencyService)
        {
            _get_One_Repository = get_One_Repository;
            _currencyService = currencyService;
        }

        public async Task<Player?> Login(UserLoginData model)
        {
            await _currencyService.Update_currencies();
            return await _get_One_Repository.GetByNameandPassword_player_Async(model.Name, model.Password);
        }
    }
}
