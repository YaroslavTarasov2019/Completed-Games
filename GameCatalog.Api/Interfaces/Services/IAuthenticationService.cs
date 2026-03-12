using GameCatalog.Api.Model.Authentication;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<int?> LoginAsync(UserLoginData model);
    }
}
