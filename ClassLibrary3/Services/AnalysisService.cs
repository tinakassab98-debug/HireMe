using HireMe.Application.Analyzers;
using HireMe.Domains.Entities;
using HireMe.Domains.Enums;
using HireMe.MSSQL.Data.Context;

namespace HireMe.Application.Services;

public class AnalysisService(AppDbContext db, IProfileAnalyzer profileAnalyzer) : IAnalysisService
{
    public async Task<Analysis> AnalyzeProfileAsync(int userId, string profileText)
    {
        var result = await profileAnalyzer.AnalyzeAsync(profileText);

        var analysis = new Analysis
        {
            UserId = userId,
            Type = AnalysisType.Profile,
            InputText = profileText,
            Score = result.Score,
            CreatedAt = DateTime.UtcNow,
            Feedbacks = result.Feedbacks.Select(f => new AnalysisFeedback
            {
                Category = f.Category,
                Weakness = f.Weakness,
                Suggestion = f.Suggestion
            }).ToList()
        };

        db.Analyses.Add(analysis);
        await db.SaveChangesAsync();

        return analysis;
    }
}