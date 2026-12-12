using HireMe.Utils.Constants;
using Microsoft.AspNetCore.Http;

namespace HireMe.Utils.ClaimsProviders;

internal class ClaimsProvider : IClaimsProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClaimsProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public long GetUserID()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(Claims.UserId);
        if (userIdClaim != null && long.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }

        throw new UnauthorizedAccessException("User ID claim is missing or invalid.");
    }

    public string GetUserEmail()
    {
        var userEmailClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(Claims.Email);
        if (userEmailClaim != null)
        {
            return userEmailClaim.Value;
        }

        throw new UnauthorizedAccessException("User email claim is missing or invalid.");
    }
}