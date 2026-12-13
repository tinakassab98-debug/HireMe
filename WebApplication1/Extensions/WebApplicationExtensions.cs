using HireMe.MSSQL.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HireMe.Api.Extensions;

public static class WebApplicationExtensions
{
    public static void ApplyDbMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
    }
}