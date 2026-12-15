
using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public interface IJobMatchAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(
        string profileText,
        string jobDescription);
}
