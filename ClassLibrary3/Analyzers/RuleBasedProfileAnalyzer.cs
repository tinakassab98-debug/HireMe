using System.Text.RegularExpressions;
using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public class RuleBasedProfileAnalyzer : IProfileAnalyzer
{
    public Task<AnalysisResult> AnalyzeAsync(string profileText)
    {
        var result = new AnalysisResult();
        var score = 100;
        var text = profileText.Trim();
        var lower = text.ToLower();
        var wordCount = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        if (wordCount < 50)
        {
            score -= 25;
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Length",
                Weakness = "The profile is too short.",
                Suggestion = "Write at least 50 words describing your experience and what you offer."
            });
        }

        if (!Regex.IsMatch(text, @"\d"))
        {
            score -= 20;
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Impact",
                Weakness = "There are no numbers or measurable results.",
                Suggestion = "Add concrete numbers, for example: reduced load time by 40%."
            });
        }

        var actionWords = new[] { "built", "led", "developed", "designed", "improved", "launched", "created" };
        if (!actionWords.Any(w => lower.Contains(w)))
        {
            score -= 20;
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "ActionWords",
                Weakness = "No strong action verbs were found.",
                Suggestion = "Start sentences with verbs like built, led, developed or improved."
            });
        }

        if (!lower.Contains("i am") && !lower.Contains("i'm") && !lower.Contains("i "))
        {
            score -= 10;
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Voice",
                Weakness = "The profile does not speak in a personal voice.",
                Suggestion = "Write in first person so the reader feels who you are."
            });
        }

        result.Score = Math.Max(score, 0);
        return Task.FromResult(result);
    }
}