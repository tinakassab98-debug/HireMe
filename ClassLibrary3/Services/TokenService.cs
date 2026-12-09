using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HireMe.Domains.Entities;
using HireMe.Utils.Constants;
using HireMe.Utils.Settings;
using Microsoft.IdentityModel.Tokens;

namespace HireMe.Application.Services;

public class TokenService(JwtSettings settings) : ITokenService
{
    public string CreateToken(User user)
    {
        var claims = new[]
        {
            new Claim(Claims.UserId, user.Id.ToString()),
            new Claim(Claims.Email, user.Email),
            new Claim(Claims.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}