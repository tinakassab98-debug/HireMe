using HireMe.Api.Models.RequestModels.AnalysisRequestModels;
using HireMe.Api.Models.ResponseModels.AnalysisResponseModels;
using HireMe.Application.Models.DTOs.AnalysisDtos;
using HireMe.Application.Models.InputModels.AnalysisInputModels;
using HireMe.Application.Validations.ValidationModels.Analysis;

namespace HireMe.Api.Mapping;

public static class AnalysisMapping
{
    public static AnalyzeProfileValidationModel ToAnalyzeProfileValidationModel(this AnalyzeProfileRequestModel request)
    {
        return new AnalyzeProfileValidationModel
        {
            ProfileText = request.ProfileText
        };
    }

    public static AnalyzeProfileInputModel ToAnalyzeProfileInputModel(this AnalyzeProfileRequestModel request, long userID)
    {
        return new AnalyzeProfileInputModel
        {
            UserID = userID,
            ProfileText = request.ProfileText
        };
    }

    public static AnalyzePostValidationModel ToAnalyzePostValidationModel(this AnalyzePostRequestModel request)
    {
        return new AnalyzePostValidationModel
        {
            PostText = request.PostText
        };
    }

    public static AnalyzePostInputModel ToAnalyzePostInputModel(this AnalyzePostRequestModel request, long userID)
    {
        return new AnalyzePostInputModel
        {
            UserID = userID,
            PostText = request.PostText
        };
    }

    public static AnalyzeJobMatchValidationModel ToAnalyzeJobMatchValidationModel(this AnalyzeJobMatchRequestModel request)
    {
        return new AnalyzeJobMatchValidationModel
        {
            ProfileText = request.ProfileText,
            JobDescription = request.JobDescription
        };
    }

    public static AnalyzeJobMatchInputModel ToAnalyzeJobMatchInputModel(this AnalyzeJobMatchRequestModel request, long userID)
    {
        return new AnalyzeJobMatchInputModel
        {
            UserID = userID,
            ProfileText = request.ProfileText,
            JobDescription = request.JobDescription
        };
    }

    public static AnalysisResponseModel ToAnalysisResponseModel(this AnalysisDto analysisDto)
    {
        return new AnalysisResponseModel
        {
            Id = analysisDto.ID,
            Type = analysisDto.Type,
            Score = analysisDto.Score,
            CreatedAt = analysisDto.CreatedAt.UtcDateTime,

            MatchedRequirements = analysisDto.MatchedRequirements,
            MissingRequirements = analysisDto.MissingRequirements,

            Feedbacks = analysisDto.Feedbacks.Select(f => new FeedbackResponseModel
            {
                Category = f.Category,
                Weakness = f.Weakness,
                Suggestion = f.Suggestion
            }).ToList()
        };
    }
}