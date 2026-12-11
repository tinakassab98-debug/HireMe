using HireMe.Api.Mapping;
using HireMe.Api.Models.RequestModels.AnalysisRequestModels;
using HireMe.Application.Services;
using HireMe.Utils.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireMe.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AnalysisController(IAnalysisService analysisService) : ControllerBase
{
    [HttpPost("profile")]
    public async Task<IActionResult> AnalyzeProfile(AnalyzeProfileRequestModel request)
    {
        var userIdClaim = User.FindFirst(Claims.UserId)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var analysis = await analysisService.AnalyzeProfileAsync(userId, request.ProfileText);

        return Ok(analysis.ToResponseModel());
    }
}