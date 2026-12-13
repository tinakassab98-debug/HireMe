using HireMe.Application.Analyzers;
using HireMe.Application.Mapping;
using HireMe.Application.Models.DTOs.AnalysisDtos;
using HireMe.Application.Models.InputModels.AnalysisInputModels;
using HireMe.Domains.Entities;
using HireMe.Domains.Enums;
using HireMe.Domains.Repositories;

namespace HireMe.Application.Services;

public class AnalysisService(
    IRepository<Analysis> analysisRepository,
    IProfileAnalyzer profileAnalyzer) : IAnalysisService
{
    public async Task<AnalysisDto> AnalyzeProfile(AnalyzeProfileInputModel analyzeProfileInputModel, CancellationToken cancellationToken)
    {
        var result = await profileAnalyzer.AnalyzeAsync(analyzeProfileInputModel.ProfileText);

        var analysis = new Analysis
        {
            UserId = analyzeProfileInputModel.UserID,
            Type = AnalysisType.Profile,
            InputText = analyzeProfileInputModel.ProfileText,
            Score = result.Score,
            Feedbacks = result.Feedbacks.Select(f => new AnalysisFeedback
            {
                Category = f.Category,
                Weakness = f.Weakness,
                Suggestion = f.Suggestion
            }).ToList()
        };

        await analysisRepository.Create(analysis, cancellationToken);
        await analysisRepository.Commit(cancellationToken);

        return analysis.ToAnalysisDto();
    }
}