using FluentValidation;
using HireMe.Api.Mapping;
using HireMe.Api.Models.RequestModels.AnalysisRequestModels;
using HireMe.Application.Services;
using HireMe.Application.Validations.ValidationModels.Analysis;
using HireMe.Utils.ClaimsProviders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireMe.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IAnalysisService _analysisService;
    private readonly IValidator<AnalyzeProfileValidationModel> _analyzeProfileValidator;
    private readonly IClaimsProvider _claimsProvider;

    public AnalysisController(
        IAnalysisService analysisService,
        IValidator<AnalyzeProfileValidationModel> analyzeProfileValidator,
        IClaimsProvider claimsProvider)
    {
        _analysisService = analysisService;
        _analyzeProfileValidator = analyzeProfileValidator;
        _claimsProvider = claimsProvider;
    }

    [HttpPost("profile")]
    public async Task<IActionResult> AnalyzeProfile([FromBody] AnalyzeProfileRequestModel request, CancellationToken cancellationToken)
    {
        var validationResult = await _analyzeProfileValidator.ValidateAsync(request.ToAnalyzeProfileValidationModel(), cancellationToken);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        var inputModel = request.ToAnalyzeProfileInputModel(_claimsProvider.GetUserID());
        var analysisDto = await _analysisService.AnalyzeProfile(inputModel, cancellationToken);

        return Ok(analysisDto.ToAnalysisResponseModel());
    }
}