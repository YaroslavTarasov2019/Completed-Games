using GameCatalog.Api.Model.Authentication;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<Player?> Login(UserLoginData model);
    }
}
