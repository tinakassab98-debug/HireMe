using HireMe.Api.Models.ResponseModels.AnalysisResponseModels;
using HireMe.Domains.Entities;

namespace HireMe.Api.Mapping;

public static class AnalysisMapping
{
    public static AnalysisResponseModel ToResponseModel(this Analysis analysis) => new()
    {
        Id = analysis.Id,
        Type = analysis.Type.ToString(),
        Score = analysis.Score,
        CreatedAt = analysis.CreatedAt,
        Feedbacks = analysis.Feedbacks.Select(f => new FeedbackResponseModel
        {
            Category = f.Category,
            Weakness = f.Weakness,
            Suggestion = f.Suggestion
        }).ToList()
    };
}