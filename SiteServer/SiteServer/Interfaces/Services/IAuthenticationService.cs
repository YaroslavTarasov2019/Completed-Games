using SiteServer.Model.Authentication;

namespace SiteServer.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<int?> LoginAsync(UserLoginData model);
    }
}
