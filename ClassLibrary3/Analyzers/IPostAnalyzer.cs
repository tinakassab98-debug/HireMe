
using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public interface IPostAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(string postText);
}

