using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Services;

public class TokenService(IConfiguration configuration)
{
    public string CreateToken(Player player)
    {
        Claim[] claims =
        [
            new Claim(ClaimTypes.NameIdentifier, player.Id.ToString()),
            new Claim(ClaimTypes.Name, player.Name)
        ];

        SymmetricSecurityKey? key = new(
            Encoding.UTF8.GetBytes(
                configuration["Jwt:Key"]!
            )
        );

        SigningCredentials? credentials = new(
            key,
            SecurityAlgorithms.HmacSha256
        );

        JwtSecurityToken? token = new(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
