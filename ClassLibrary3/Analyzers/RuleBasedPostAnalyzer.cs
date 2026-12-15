
using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public class RuleBasedPostAnalyzer : IPostAnalyzer
{
    public Task<AnalysisResult> AnalyzeAsync(string postText)
    {
        var result = new AnalysisResult();
        var score = 100;

        var text = postText.Trim();
        var lower = text.ToLower();

        var wordCount = text.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        ).Length;

        // 1. Length
        if (wordCount < 30)
        {
            score -= 20;

            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Length",
                Weakness = "The post is too short.",
                Suggestion = "Add more details, examples, and useful information."
            });
        }

        // 2. Hook
        var firstLine = text.Split('\n')[0].Trim();

        if (firstLine.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        ).Length < 5)
        {
            score -= 20;

            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Hook",
                Weakness = "The opening line may not attract attention.",
                Suggestion = "Start with an interesting question, statement, or surprising fact."
            });
        }

        // 3. Engagement
        var engagementWords = new[]
        {
            "what do you think",
            "share your thoughts",
            "let me know",
            "comment below",
            "do you agree",
            "have you ever"
        };

        if (!text.Contains('?') &&
            !engagementWords.Any(w => lower.Contains(w)))
        {
            score -= 20;

            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Engagement",
                Weakness = "The post does not encourage audience interaction.",
                Suggestion = "Add a question or call to action to encourage comments."
            });
        }

        // 4. Clarity
        if (!text.Contains('.') &&
            !text.Contains('!') &&
            !text.Contains('?'))
        {
            score -= 20;

            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Clarity",
                Weakness = "The post lacks clear sentence structure.",
                Suggestion = "Use clear sentences and proper punctuation to improve readability."
            });
        }

        result.Score = Math.Max(score, 0);

        return Task.FromResult(result);
    }
}
