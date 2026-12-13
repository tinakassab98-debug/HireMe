using HireMe.Application.Models.DTOs.AnalysisDtos;
using HireMe.Application.Models.InputModels.AnalysisInputModels;

namespace HireMe.Application.Services;

public interface IAnalysisService
{
    Task<AnalysisDto> AnalyzeProfile(AnalyzeProfileInputModel analyzeProfileInputModel, CancellationToken cancellationToken);
}