using System.Reflection;
using HireMe.Domains.Repositories;
using HireMe.MSSQL.Data.Configurations;
using HireMe.MSSQL.Data.Context;
using HireMe.MSSQL.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HireMe.MSSQL.Data.DI;

public static class IServiceCollections
{
    public static IServiceCollection AddHireMeMSSQLData(
        this IServiceCollection services,
        IConfigurationSection configurationSection)
    {
        var migrationsAssembly = typeof(AppDbContext).GetTypeInfo().Assembly.GetName().Name;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(GetDbConfiguration(configurationSection).ConnectionString, optionsBuilder =>
            {
                optionsBuilder.MigrationsAssembly(migrationsAssembly);
                optionsBuilder.EnableRetryOnFailure(maxRetryCount: 15);
            }));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }

    private static DbConfiguration GetDbConfiguration(IConfigurationSection configurationSection)
    {
        var server = configurationSection["Server"]!;
        var username = configurationSection["Username"] ?? string.Empty;
        var password = configurationSection["Password"] ?? string.Empty;
        var database = configurationSection["Database"]!;
        return new DbConfiguration(server, username, password, database);
    }
}
