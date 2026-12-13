using HireMe.Application.Mapping;
using HireMe.Application.Models.DTOs.UserDtos;
using HireMe.Application.Models.InputModels.UserInputModels;
using HireMe.Domains.Entities;
using HireMe.Domains.Repositories;
using HireMe.Utils.Constants;
using Microsoft.AspNetCore.Identity;

namespace HireMe.Application.Services;

public class UserService(
    IRepository<User> userRepository,
    IRepository<Role> roleRepository,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService) : IUserService
{
    public async Task<UserLoginDto?> Login(UserLoginInputModel userLoginInputModel, CancellationToken cancellationToken)
    {
        string includes = $"{nameof(User.UserRoles)}.{nameof(UserRole.Role)}";
        var email = userLoginInputModel.Email.Trim().ToLowerInvariant();

        var user = await userRepository.GetOneByFilter(x => x.Email.ToLower() == email, includes, cancellationToken);

        if (user is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, userLoginInputModel.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = tokenService.GenerateToken(user);
        return user.ToUserLoginDto(token);
    }

    public async Task<UserDto> CreateUser(CreateUserInputModel createUserInputModel, CancellationToken cancellationToken)
    {
        var memberRole = await roleRepository.GetOneByFilter(r => r.Name == Roles.Member, string.Empty, cancellationToken)
            ?? throw new InvalidOperationException("Default role 'Member' was not found.");

        var user = new User
        {
            Name = createUserInputModel.Name.Trim(),
            Email = createUserInputModel.Email.Trim().ToLowerInvariant(),
            PhoneNumber = createUserInputModel.PhoneNumber.Trim()
        };
        user.PasswordHash = passwordHasher.HashPassword(user, createUserInputModel.Password);
        user.UserRoles.Add(new UserRole { Role = memberRole });

        await userRepository.Create(user, cancellationToken);
        await userRepository.Commit(cancellationToken);

        return user.ToUserDto();
    }

    public async Task<bool> CheckEmailExitense(string email, long? userID = null)
    {
        var emailToLower = email.Trim().ToLowerInvariant();

        if (userID is null)
            return await userRepository.Any(x => x.Email.ToLower() == emailToLower);

        return await userRepository.Any(x => x.Email.ToLower() == emailToLower && x.ID != userID);
    }

    public async Task<bool> CheckPhoneNumberExistence(string phoneNumber, long? userID = null)
    {
        var phone = phoneNumber.Trim();

        if (userID is null)
            return await userRepository.Any(x => x.PhoneNumber == phone);

        return await userRepository.Any(x => x.PhoneNumber == phone && x.ID != userID);
    }

    public bool IsPasswordValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;
        if (password.Length < 8)
            return false;
        if (!password.Any(char.IsUpper))
            return false;
        if (!password.Any(char.IsLower))
            return false;
        if (!password.Any(char.IsDigit))
            return false;
        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            return false;
        return true;
    }
}