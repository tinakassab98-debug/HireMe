using HireMe.Domains.Entities;
using HireMe.MSSQL.Data.Context;
using HireMe.Utils.Constants;
using Microsoft.EntityFrameworkCore;

namespace HireMe.Application.Services;

public class UserService(AppDbContext db) : IUserService
{
    public async Task<User?> RegisterAsync(string email, string password)
    {
        email = email.Trim().ToLower();

        if (await db.Users.AnyAsync(u => u.Email == email))
            return null;

        var user = new User
        {
            Email = email,
            Role = Roles.Member,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        email = email.Trim().ToLower();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return null;

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }
}