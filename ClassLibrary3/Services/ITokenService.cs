using HireMe.Application.Models;
using HireMe.Domains.Entities;

namespace HireMe.Application.Services;

public interface ITokenService
{
    TokenGeneratorModel GenerateToken(User user);
}