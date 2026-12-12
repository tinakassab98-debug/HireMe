using HireMe.Domains.Entities;

namespace HireMe.Application.Services;

public interface IAnalysisService
{
    Task<Analysis> AnalyzeProfileAsync(long userId, string profileText);
}