using System.Text.Json;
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
    IProfileAnalyzer profileAnalyzer,
    IPostAnalyzer postAnalyzer,
    IJobMatchAnalyzer jobMatchAnalyzer) : IAnalysisService
{
    public async Task<AnalysisDto> AnalyzeProfile(
        AnalyzeProfileInputModel analyzeProfileInputModel,
        CancellationToken cancellationToken)
    {
        var result = await profileAnalyzer.AnalyzeAsync(
            analyzeProfileInputModel.ProfileText);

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

    public async Task<AnalysisDto> AnalyzePost(
        AnalyzePostInputModel analyzePostInputModel,
        CancellationToken cancellationToken)
    {
        var result = await postAnalyzer.AnalyzeAsync(
            analyzePostInputModel.PostText);

        var analysis = new Analysis
        {
            UserId = analyzePostInputModel.UserID,
            Type = AnalysisType.Post,
            InputText = analyzePostInputModel.PostText,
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

    public async Task<AnalysisDto> AnalyzeJobMatch(
        AnalyzeJobMatchInputModel analyzeJobMatchInputModel,
        CancellationToken cancellationToken)
    {
        var result = await jobMatchAnalyzer.AnalyzeAsync(
            analyzeJobMatchInputModel.ProfileText,
            analyzeJobMatchInputModel.JobDescription);

        var analysis = new Analysis
        {
            UserId = analyzeJobMatchInputModel.UserID,
            Type = AnalysisType.JobMatch,
            InputText = analyzeJobMatchInputModel.ProfileText,
            JobDescription = analyzeJobMatchInputModel.JobDescription,
            Score = result.Score,

            MatchedRequirementsJson = JsonSerializer.Serialize(
                result.MatchedRequirements),

            MissingRequirementsJson = JsonSerializer.Serialize(
                result.MissingRequirements),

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

    public async Task<IEnumerable<AnalysisDto>> GetAnalysisHistory(
        long userID,
        CancellationToken cancellationToken)
    {
        var analyses = await analysisRepository.GetManyAsNoTracking(
            a => a.UserId == userID,
            "Feedbacks",
            false,
            cancellationToken);

        return analyses
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => a.ToAnalysisDto())
            .ToList();
    }
}