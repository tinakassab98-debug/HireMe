using HireMe.Application.Models;
using HireMe.Application.Models.DTOs.UserDtos;
using HireMe.Domains.Entities;

namespace HireMe.Application.Mapping;

public static class UserMapping
{
    public static UserDto ToUserDto(this User user)
    {
        return new UserDto
        {
            ID = user.ID,
            Name = user.Name,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber
        };
    }

    public static UserLoginDto ToUserLoginDto(this User user, TokenGeneratorModel tokenData)
    {
        return new UserLoginDto
        {
            ID = user.ID,
            Name = user.Name,
            Email = user.Email,
            TokenData = tokenData
        };
    }
}