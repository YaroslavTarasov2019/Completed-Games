using GameCatalog.Api.Model.Authentication;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IAuthenticationService
    {
        int? Login(UserLoginData model);
    }
}
