using HireMe.Api.Models.ResponseModels.UserResponseModels;
using HireMe.Domains.Entities;

namespace HireMe.Api.Mapping;

public static class UserMapping
{
    public static UserResponseModel ToResponseModel(this User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Role = user.Role
    };
}