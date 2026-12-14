using HireMe.Api.Models.RequestModels.UserRequestModels;
using HireMe.Api.Models.ResponseModels.UserResponseModels;
using HireMe.Application.Models.DTOs.UserDtos;
using HireMe.Application.Models.InputModels.UserInputModels;
using HireMe.Application.Validations.ValidationModels.User;

namespace HireMe.Api.Mapping;

public static class UserMapping
{
    public static CreateUserValidationModel ToCreateUserValidationModel(this CreateUserRequestModel request)
    {
        return new CreateUserValidationModel
        {
            Email = request.Email,
            Password = request.Password,
            PhoneNumber = request.PhoneNumber
        };
    }

    public static CreateUserInputModel ToCreateUserInputModel(this CreateUserRequestModel request)
    {
        return new CreateUserInputModel
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password,
            PhoneNumber = request.PhoneNumber
        };
    }

    public static UserLoginInputModel ToUserLoginInputModel(this UserLoginRequestModel request)
    {
        return new UserLoginInputModel
        {
            Email = request.Email,
            Password = request.Password
        };
    }

    public static UserResponseModel ToUserResponseModel(this UserDto userDto)
    {
        return new UserResponseModel
        {
            ID = userDto.ID,
            Name = userDto.Name,
            Email = userDto.Email
        };
    }

    public static UserLoginResponseModel ToUserLoginResponseModel(this UserLoginDto userLoginDto)
    {
        return new UserLoginResponseModel
        {
            ID = userLoginDto.ID,
            Name = userLoginDto.Name,
            Email = userLoginDto.Email,
            Token = userLoginDto.TokenData.Token,
            TokenExpiration = userLoginDto.TokenData.Expiration
        };
    }
}