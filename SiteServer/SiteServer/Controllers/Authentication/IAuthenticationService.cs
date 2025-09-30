using SiteServer.Model.Authentication;

namespace SiteServer.Controllers.Authentication
{
    public interface IAuthenticationService
    {
        Task<int?> LoginAsync(UserLoginData model);
    }
}
