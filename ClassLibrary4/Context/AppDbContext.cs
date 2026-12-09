using HireMe.Domains.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireMe.MSSQL.Data.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<AnalysisFeedback> AnalysisFeedbacks => Set<AnalysisFeedback>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        b.Entity<Analysis>()
            .HasOne(a => a.User)
            .WithMany(u => u.Analyses)
            .HasForeignKey(a => a.UserId);

        b.Entity<Analysis>()
            .HasIndex(a => new { a.UserId, a.CreatedAt });

        b.Entity<AnalysisFeedback>()
            .HasOne(f => f.Analysis)
            .WithMany(a => a.Feedbacks)
            .HasForeignKey(f => f.AnalysisId);
    }
}