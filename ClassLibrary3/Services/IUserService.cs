using HireMe.Domains.Entities;

namespace HireMe.Application.Services;

public interface IUserService
{
    Task<User?> RegisterAsync(string email, string password);
    Task<User?> LoginAsync(string email, string password);
}