using HireMe.Domains.Entities;

namespace HireMe.Application.Services;

public interface ITokenService
{
    string CreateToken(User user);
}