using HireMe.Application.Models.DTOs.AnalysisDtos;
using HireMe.Application.Models.InputModels.AnalysisInputModels;

namespace HireMe.Application.Services;

public interface IAnalysisService
{
    Task<AnalysisDto> AnalyzeProfile(
        AnalyzeProfileInputModel analyzeProfileInputModel,
        CancellationToken cancellationToken);

    Task<AnalysisDto> AnalyzePost(
        AnalyzePostInputModel analyzePostInputModel,
        CancellationToken cancellationToken);

    Task<AnalysisDto> AnalyzeJobMatch(
        AnalyzeJobMatchInputModel analyzeJobMatchInputModel,
        CancellationToken cancellationToken);

    Task<IEnumerable<AnalysisDto>> GetAnalysisHistory(
        long userID,
        CancellationToken cancellationToken);
}