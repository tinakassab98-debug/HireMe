using FluentValidation;
using HireMe.Application.Analyzers;
using HireMe.Application.Services;
using HireMe.Application.Services.RoleServices;
using HireMe.Application.Validations.ValidationModels.Analysis;
using HireMe.Application.Validations.ValidationModels.User;
using HireMe.Application.Validations.Validators.Analysis;
using HireMe.Application.Validations.Validators.User;
using HireMe.Domains.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HireMe.Application.DI;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IProfileAnalyzer, RuleBasedProfileAnalyzer>();
        services.AddScoped<IPostAnalyzer, RuleBasedPostAnalyzer>();

        services.AddHttpClient<IJobMatchAnalyzer, GeminiJobMatchAnalyzer>();

        services.AddScoped<IAnalysisService, AnalysisService>();

        return services;
    }

    public static IServiceCollection AddApplicationValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateUserValidationModel>, CreateUserValidator>();
        services.AddScoped<IValidator<AnalyzeProfileValidationModel>, AnalyzeProfileValidator>();
        services.AddScoped<IValidator<AnalyzePostValidationModel>, AnalyzePostValidator>();
        services.AddScoped<IValidator<AnalyzeJobMatchValidationModel>, AnalyzeJobMatchValidator>();

        return services;
    }
}