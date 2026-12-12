using FluentValidation;
using HireMe.Api.Mapping;
using HireMe.Api.Models.RequestModels.UserRequestModels;
using HireMe.Api.Models.ResponseModels.UserResponseModels;
using HireMe.Application.Services;
using HireMe.Application.Validations.ValidationModels.User;
using HireMe.Utils.ClaimsProviders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireMe.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IValidator<CreateUserValidationModel> _createUserValidator;
    private readonly IClaimsProvider _claimsProvider;

    public UserController(
        IUserService userService,
        IValidator<CreateUserValidationModel> createUserValidator,
        IClaimsProvider claimsProvider)
    {
        _userService = userService;
        _createUserValidator = createUserValidator;
        _claimsProvider = claimsProvider;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequestModel createUserRequestModel, CancellationToken cancellationToken)
    {
        var validationModel = createUserRequestModel.ToCreateUserValidationModel();
        var validationResult = await _createUserValidator.ValidateAsync(validationModel, cancellationToken);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        var inputModel = createUserRequestModel.ToCreateUserInputModel();
        var userDto = await _userService.CreateUser(inputModel, cancellationToken);

        return Ok(userDto.ToUserResponseModel());
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<UserLoginResponseModel>> Login([FromBody] UserLoginRequestModel userLoginRequestModel, CancellationToken cancellationToken)
    {
        var inputModel = userLoginRequestModel.ToUserLoginInputModel();
        var loginResult = await _userService.Login(inputModel, cancellationToken);

        if (loginResult is null)
            return Unauthorized("Invalid email or password.");

        Response.Cookies.Append("token", loginResult.TokenData.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = loginResult.TokenData.Expiration
        });

        return Ok(loginResult.ToUserLoginResponseModel());
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            UserID = _claimsProvider.GetUserID(),
            Email = _claimsProvider.GetUserEmail()
        });
    }
}