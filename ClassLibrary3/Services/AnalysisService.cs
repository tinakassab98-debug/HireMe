using HireMe.Application.Analyzers;
using HireMe.Domains.Entities;
using HireMe.Domains.Enums;
using HireMe.Domains.Repositories;

namespace HireMe.Application.Services;

public class AnalysisService(
    IRepository<Analysis> analysisRepository,
    IProfileAnalyzer profileAnalyzer) : IAnalysisService
{
    public async Task<Analysis> AnalyzeProfileAsync(long userId, string profileText)
    {
        var result = await profileAnalyzer.AnalyzeAsync(profileText);

        var analysis = new Analysis
        {
            UserId = userId,
            Type = AnalysisType.Profile,
            InputText = profileText,
            Score = result.Score,
            Feedbacks = result.Feedbacks.Select(f => new AnalysisFeedback
            {
                Category = f.Category,
                Weakness = f.Weakness,
                Suggestion = f.Suggestion
            }).ToList()
        };

        await analysisRepository.Create(analysis);
        await analysisRepository.Commit();

        return analysis;
    }
}