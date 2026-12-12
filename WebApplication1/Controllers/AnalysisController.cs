using HireMe.Api.Mapping;
using HireMe.Api.Models.RequestModels.AnalysisRequestModels;
using HireMe.Application.Services;
using HireMe.Utils.ClaimsProviders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireMe.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AnalysisController(IAnalysisService analysisService, IClaimsProvider claimsProvider) : ControllerBase
{
    [HttpPost("profile")]
    public async Task<IActionResult> AnalyzeProfile(AnalyzeProfileRequestModel request)
    {
        var userId = claimsProvider.GetUserID();

        var analysis = await analysisService.AnalyzeProfileAsync(userId, request.ProfileText);

        return Ok(analysis.ToResponseModel());
    }
}