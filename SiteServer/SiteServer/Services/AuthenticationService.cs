using SiteServer.Model.Authentication;
using SiteServer.DataBaseModel;
using Microsoft.AspNetCore.Identity;
using SiteServer.Contexts;
using SiteServer.Interfaces.Services;

namespace SiteServer.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        //      private readonly PasswordHasher<UserData> _passwordHasher = new();

        private Dictionary<string, List<string>> userData = new Dictionary<string, List<string>>()
        {
            { "Yaroslav", new List<string> { "101010", "4" } },
            { "Denys", new List<string> { "111111", "3" } }
        };

        public AuthenticationService()
        {
            
        }

        public async Task<int?> LoginAsync(UserLoginData model)
        {
            foreach (var pair in userData)
                if (pair.Key == model.Email && pair.Value[0] == model.Password)
                    return Convert.ToInt32(pair.Value[1]);
                
            return null;
        }
    }
}
