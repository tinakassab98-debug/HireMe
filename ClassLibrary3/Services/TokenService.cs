using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HireMe.Application.Models;
using HireMe.Domains.Entities;
using HireMe.Utils.Constants;
using HireMe.Utils.Settings;
using Microsoft.IdentityModel.Tokens;

namespace HireMe.Application.Services;

public class TokenService(JwtSettings settings) : ITokenService
{
    public TokenGeneratorModel GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(Claims.UserId, user.ID.ToString()),
            new(Claims.Email, user.Email)
        };

        claims.AddRange(user.UserRoles.Select(ur => new Claim(Claims.Role, ur.Role.Name)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expiration,
            signingCredentials: creds);

        return new TokenGeneratorModel
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration
        };
    }
}