using HireMe.Application.Models.DTOs.UserDtos;
using HireMe.Application.Models.InputModels.UserInputModels;

namespace HireMe.Application.Services;

public interface IUserService
{
    Task<UserLoginDto?> Login(UserLoginInputModel userLoginInputModel, CancellationToken cancellationToken);
    Task<UserDto> CreateUser(CreateUserInputModel createUserInputModel, CancellationToken cancellationToken);
    Task<bool> CheckEmailExitense(string email, long? userID = null);
    Task<bool> CheckPhoneNumberExistence(string phoneNumber, long? userID = null);
    bool IsPasswordValid(string password);
}