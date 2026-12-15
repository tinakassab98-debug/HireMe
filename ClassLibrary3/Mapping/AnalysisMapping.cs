using System.Text.Json;
using HireMe.Application.Models.DTOs.AnalysisDtos;
using HireMe.Domains.Entities;

namespace HireMe.Application.Mapping;

public static class AnalysisMapping
{
    public static AnalysisDto ToAnalysisDto(this Analysis analysis)
    {
        return new AnalysisDto
        {
            ID = analysis.ID,
            Type = analysis.Type.ToString(),
            Score = analysis.Score,
            CreatedAt = analysis.CreatedAt,

            Feedbacks = analysis.Feedbacks.Select(f => new AnalysisFeedbackDto
            {
                Category = f.Category,
                Weakness = f.Weakness,
                Suggestion = f.Suggestion
            }).ToList(),

            MatchedRequirements = DeserializeRequirements(
                analysis.MatchedRequirementsJson),

            MissingRequirements = DeserializeRequirements(
                analysis.MissingRequirementsJson)
        };
    }

    private static List<string> DeserializeRequirements(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new List<string>();

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json)
                   ?? new List<string>();
        }
        catch (JsonException)
        {
            return new List<string>();
        }
    }
}