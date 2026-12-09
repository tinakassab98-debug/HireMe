
using HireMe.Domains.Repositories;
using HireMe.MSSQL.Data.Context;
using HireMe.MSSQL.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HireMe.MSSQL.Data.DI
{
    public static class IServiceCollections
    {
        public static IServiceCollection AddHireMeMSSQLData(
            this IServiceCollection services,
            IConfigurationSection configurationSection)
        {
            var connectionString = configurationSection["ConnectionString"];

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            return services;
        }
    }
}
