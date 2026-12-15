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
    private readonly IValidator<AnalyzePostValidationModel> _analyzePostValidator;
    private readonly IValidator<AnalyzeJobMatchValidationModel> _analyzeJobMatchValidator;
    private readonly IClaimsProvider _claimsProvider;

    public AnalysisController(
        IAnalysisService analysisService,
        IValidator<AnalyzeProfileValidationModel> analyzeProfileValidator,
        IValidator<AnalyzePostValidationModel> analyzePostValidator,
        IValidator<AnalyzeJobMatchValidationModel> analyzeJobMatchValidator,
        IClaimsProvider claimsProvider)
    {
        _analysisService = analysisService;
        _analyzeProfileValidator = analyzeProfileValidator;
        _analyzePostValidator = analyzePostValidator;
        _analyzeJobMatchValidator = analyzeJobMatchValidator;
        _claimsProvider = claimsProvider;
    }

    [HttpPost("profile")]
    public async Task<IActionResult> AnalyzeProfile(
        [FromBody] AnalyzeProfileRequestModel request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _analyzeProfileValidator.ValidateAsync(
            request.ToAnalyzeProfileValidationModel(), cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

        var inputModel = request.ToAnalyzeProfileInputModel(_claimsProvider.GetUserID());

        var analysisDto = await _analysisService.AnalyzeProfile(inputModel, cancellationToken);

        return Ok(analysisDto.ToAnalysisResponseModel());
    }

    [HttpPost("post")]
    public async Task<IActionResult> AnalyzePost(
        [FromBody] AnalyzePostRequestModel request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _analyzePostValidator.ValidateAsync(
            request.ToAnalyzePostValidationModel(), cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

        var inputModel = request.ToAnalyzePostInputModel(_claimsProvider.GetUserID());

        var analysisDto = await _analysisService.AnalyzePost(inputModel, cancellationToken);

        return Ok(analysisDto.ToAnalysisResponseModel());
    }

    [HttpPost("job-match")]
    public async Task<IActionResult> AnalyzeJobMatch(
        [FromBody] AnalyzeJobMatchRequestModel request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _analyzeJobMatchValidator.ValidateAsync(
            request.ToAnalyzeJobMatchValidationModel(), cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

        var inputModel = request.ToAnalyzeJobMatchInputModel(_claimsProvider.GetUserID());

        var analysisDto = await _analysisService.AnalyzeJobMatch(inputModel, cancellationToken);

        return Ok(analysisDto.ToAnalysisResponseModel());
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetAnalysisHistory(
        CancellationToken cancellationToken)
    {
        var userID = _claimsProvider.GetUserID();

        var history = await _analysisService.GetAnalysisHistory(
            userID,
            cancellationToken);

        return Ok(history.Select(a => a.ToAnalysisResponseModel()));
    }
}