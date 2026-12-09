using HireMe.Api.Mapping;
using HireMe.Api.Models.RequestModels.UserRequestModels;
using HireMe.Api.Models.ResponseModels.UserResponseModels;
using HireMe.Application.Services;
using HireMe.Utils.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService, ITokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterRequestModel request)
    {
        var user = await userService.RegisterAsync(request.Email, request.Password);

        if (user == null)
            return BadRequest("This email is already registered.");

        return Ok(user.ToResponseModel());
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UserLoginRequestModel request)
    {
        var user = await userService.LoginAsync(request.Email, request.Password);

        if (user == null)
            return Unauthorized("Invalid email or password.");

        return Ok(new UserLoginResponseModel
        {
            Token = tokenService.CreateToken(user),
            User = user.ToResponseModel()
        });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            UserId = User.FindFirst(Claims.UserId)?.Value,
            Email = User.FindFirst(Claims.Email)?.Value,
            Role = User.FindFirst(Claims.Role)?.Value
        });
    }
}