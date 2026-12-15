using System.Text;
using System.Text.Json;
using HireMe.Application.Models;
using Microsoft.Extensions.Configuration;

namespace HireMe.Application.Analyzers;

public class GeminiJobMatchAnalyzer(
    HttpClient httpClient,
    IConfiguration configuration) : IJobMatchAnalyzer
{
    private const string Model = "gemini-3.5-flash-lite";

    public async Task<AnalysisResult> AnalyzeAsync(
        string profileText,
        string jobDescription)
    {
        var apiKey = configuration["Gemini:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_API_KEY")
        {
            throw new InvalidOperationException(
                "Gemini API Key is missing or invalid.");
        }

        var prompt = $$"""
        You are a professional recruitment and career analysis AI.

        Analyze the candidate profile against the job description.

        IMPORTANT RULES:
        - Support ALL professions and industries.
        - Do not assume the candidate works in administration or technology.
        - Extract skills, qualifications, education and experience relevant to the job.
        - Identify requirements that match the candidate's profile.
        - Identify requirements that are missing or not demonstrated.
        - Recognize equivalent skills when appropriate.
        - Never invent qualifications, experience or skills.
        - Calculate a realistic match score between 0 and 100.
        - Give useful, specific feedback based on the actual job.

        Return ONLY valid JSON using this exact structure:

        {
          "score": 75,
          "matchedRequirements": ["Requirement 1"],
          "missingRequirements": ["Requirement 2"],
          "feedbacks": [
            {
              "category": "Missing Skills",
              "weakness": "Description of the weakness",
              "suggestion": "How the candidate can improve"
            }
          ]
        }

        CANDIDATE PROFILE:
        {{profileText}}

        JOB DESCRIPTION:
        {{jobDescription}}
        """;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                temperature = 0.2
            }
        };

        var json = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent");

        request.Headers.Add("x-goog-api-key", apiKey);

        request.Content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        using var response = await httpClient.SendAsync(request);

        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API error ({(int)response.StatusCode}): {responseContent}");
        }

        using var document = JsonDocument.Parse(responseContent);

        var generatedText = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(generatedText))
        {
            throw new InvalidOperationException(
                "Gemini returned an empty analysis.");
        }

        var result = JsonSerializer.Deserialize<AnalysisResult>(
            generatedText,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (result == null)
        {
            throw new InvalidOperationException(
                "Could not read Gemini analysis result.");
        }

        result.Score = Math.Clamp(result.Score, 0, 100);
        result.Feedbacks ??= new List<FeedbackItem>();
        result.MatchedRequirements ??= new List<string>();
        result.MissingRequirements ??= new List<string>();

        return result;
    }
}