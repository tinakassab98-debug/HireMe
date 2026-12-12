using HireMe.Domains.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireMe.MSSQL.Data.Extensions;

public static class ModelBuilderExtensions
{
    private static readonly DateTimeOffset SeedDate = new(2026, 12, 12, 0, 0, 0, TimeSpan.Zero);

    public static void SeedData(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { ID = 1, Name = "Admin", CreatedAt = SeedDate },
            new Role { ID = 2, Name = "Member", CreatedAt = SeedDate }
        );
    }
}