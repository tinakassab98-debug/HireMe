using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public interface IProfileAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(string profileText);
}