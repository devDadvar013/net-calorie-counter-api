using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CalorieCounter.Api.Services;

/// <summary>
/// تولید توکن JWT با همان ساختار NestJS:
/// HS256، ادعای sub = شناسه کاربر و email، انقضای ۷ روز، بدون issuer/audience.
/// </summary>
public class TokenService
{
    private readonly string _secret;

    public TokenService(IConfiguration config)
    {
        // HS256 به کلید حداقل ۳۲ بایتی نیاز دارد.
        _secret = config["Jwt:Secret"] ?? "calorie-counter-dev-secret-change-me-in-production";
    }

    public string Create(string userId, string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("sub", userId),
            new Claim("email", email),
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
