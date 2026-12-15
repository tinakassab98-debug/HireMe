using System.Text.RegularExpressions;
using HireMe.Application.Models;

namespace HireMe.Application.Analyzers;

public class RuleBasedJobMatchAnalyzer : IJobMatchAnalyzer
{
    private class JobRequirement
    {
        public string Name { get; set; } = string.Empty;
        public int Weight { get; set; }
        public string[] Keywords { get; set; } = Array.Empty<string>();
    }

    private static readonly List<JobRequirement> Requirements = new()
    {
        new JobRequirement
        {
            Name = "Administrative Operations",
            Weight = 15,
            Keywords = new[]
            {
                "administrative", "administration",
                "office operations", "office management",
                "administrative assistant"
            }
        },
        new JobRequirement
        {
            Name = "Reporting and Documentation",
            Weight = 15,
            Keywords = new[]
            {
                "reports", "reporting", "invoices",
                "business documents", "documentation",
                "quotations", "financial records"
            }
        },
        new JobRequirement
        {
            Name = "Data Entry and Digital Records",
            Weight = 10,
            Keywords = new[]
            {
                "data entry", "digital records",
                "record keeping", "database",
                "records management"
            }
        },
        new JobRequirement
        {
            Name = "Scheduling and Coordination",
            Weight = 10,
            Keywords = new[]
            {
                "scheduling", "appointments",
                "meetings", "calendar management",
                "schedule management", "coordination"
            }
        },
        new JobRequirement
        {
            Name = "Communication and Customer Service",
            Weight = 15,
            Keywords = new[]
            {
                "communication", "client relations",
                "customer service", "customer inquiries",
                "supplier communication", "client communication"
            }
        },
        new JobRequirement
        {
            Name = "Procurement and Delivery Coordination",
            Weight = 10,
            Keywords = new[]
            {
                "purchase orders", "procurement",
                "order processing", "delivery coordination",
                "deliveries", "supplier coordination"
            }
        },
        new JobRequirement
        {
            Name = "Inventory and Stock Management",
            Weight = 10,
            Keywords = new[]
            {
                "inventory management", "inventory tracking",
                "stock management", "stock control",
                "stock count"
            }
        },
        new JobRequirement
        {
            Name = "Problem Solving",
            Weight = 5,
            Keywords = new[]
            {
                "problem solving", "issue resolution",
                "complaint handling", "customer complaints"
            }
        },
        new JobRequirement
        {
            Name = "Operations Support",
            Weight = 10,
            Keywords = new[]
            {
                "operations support", "daily operations",
                "operational activities", "management support",
                "operations management"
            }
        }
    };

    public Task<AnalysisResult> AnalyzeAsync(
        string profileText,
        string jobDescription)
    {
        var result = new AnalysisResult();

        if (string.IsNullOrWhiteSpace(profileText) ||
            string.IsNullOrWhiteSpace(jobDescription))
        {
            result.Score = 0;
            return Task.FromResult(result);
        }

        var jobRequirements = Requirements
            .Where(r => ContainsAny(jobDescription, r.Keywords))
            .ToList();

        if (!jobRequirements.Any())
        {
            result.Score = 0;
            return Task.FromResult(result);
        }

        var matchedRequirements = jobRequirements
            .Where(r => ContainsAny(profileText, r.Keywords))
            .ToList();

        var missingRequirements = jobRequirements
            .Except(matchedRequirements)
            .ToList();

        // Store matched and missing requirements
        result.MatchedRequirements = matchedRequirements
            .Select(r => r.Name)
            .ToList();

        result.MissingRequirements = missingRequirements
            .Select(r => r.Name)
            .ToList();

        // Calculate weighted score
        var totalWeight = jobRequirements.Sum(r => r.Weight);
        var matchedWeight = matchedRequirements.Sum(r => r.Weight);

        result.Score = (int)Math.Round(
            (double)matchedWeight / totalWeight * 100);

        if (missingRequirements.Any())
        {
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Missing Skills",
                Weakness = "Your profile does not clearly demonstrate these job requirements: "
                    + string.Join(", ",
                        missingRequirements.Select(r => r.Name)),
                Suggestion = "Highlight relevant experience and skills related to these requirements if you have them."
            });
        }

        if (result.Score < 50)
        {
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Low Match",
                Weakness = "Your profile currently matches a limited number of the main job requirements.",
                Suggestion = "Improve your profile by adding relevant experience, responsibilities, and professional skills."
            });
        }
        else if (result.Score < 75)
        {
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Moderate Match",
                Weakness = "Your profile matches several job requirements, but some important areas are missing.",
                Suggestion = "Highlight additional relevant qualifications and experience to improve your match."
            });
        }
        else
        {
            result.Feedbacks.Add(new FeedbackItem
            {
                Category = "Strong Match",
                Weakness = "Your profile demonstrates strong alignment with the main job requirements.",
                Suggestion = "Keep your profile updated and tailor your experience to each job opportunity."
            });
        }

        return Task.FromResult(result);
    }

    private static bool ContainsAny(
        string text,
        IEnumerable<string> keywords)
    {
        return keywords.Any(keyword =>
            Regex.IsMatch(
                text,
                $@"(?<![a-zA-Z0-9]){Regex.Escape(keyword)}(?![a-zA-Z0-9])",
                RegexOptions.IgnoreCase));
    }
}