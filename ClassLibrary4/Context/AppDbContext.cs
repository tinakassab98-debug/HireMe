using HireMe.Domains.Entities;
using HireMe.MSSQL.Data.Extensions;
using Microsoft.EntityFrameworkCore;

namespace HireMe.MSSQL.Data.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<ProfileSkill> ProfileSkills => Set<ProfileSkill>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<JobPostingSkill> JobPostingSkills => Set<JobPostingSkill>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<AnalysisFeedback> AnalysisFeedbacks => Set<AnalysisFeedback>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // ---------- User ----------
        b.Entity<User>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.HasIndex(e => e.Email).IsUnique();

            // User 1-1 Profile
            entity.HasOne(u => u.Profile)
                  .WithOne(p => p.User)
                  .HasForeignKey<Profile>(p => p.UserId);
        });

        // ---------- Role ----------
        b.Entity<Role>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ---------- User many-to-many Role ----------
        b.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.HasOne(ur => ur.User)
                  .WithMany(u => u.UserRoles)
                  .HasForeignKey(ur => ur.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                  .WithMany(r => r.UserRoles)
                  .HasForeignKey(ur => ur.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Profile 1-many ----------
        b.Entity<Experience>()
            .HasOne(e => e.Profile)
            .WithMany(p => p.Experiences)
            .HasForeignKey(e => e.ProfileId);

        b.Entity<Education>()
            .HasOne(e => e.Profile)
            .WithMany(p => p.Educations)
            .HasForeignKey(e => e.ProfileId);

        // ---------- Profile many-to-many Skill ----------
        b.Entity<ProfileSkill>(entity =>
        {
            entity.HasKey(ps => new { ps.ProfileId, ps.SkillId });

            entity.HasOne(ps => ps.Profile)
                  .WithMany(p => p.ProfileSkills)
                  .HasForeignKey(ps => ps.ProfileId);

            entity.HasOne(ps => ps.Skill)
                  .WithMany(s => s.ProfileSkills)
                  .HasForeignKey(ps => ps.SkillId);
        });

        b.Entity<Skill>()
            .HasIndex(s => s.Name)
            .IsUnique();

        // ---------- Company 1-many JobPosting ----------
        b.Entity<JobPosting>()
            .HasOne(j => j.Company)
            .WithMany(c => c.JobPostings)
            .HasForeignKey(j => j.CompanyId);

        // ---------- JobPosting many-to-many Skill ----------
        b.Entity<JobPostingSkill>(entity =>
        {
            entity.HasKey(js => new { js.JobPostingId, js.SkillId });

            entity.HasOne(js => js.JobPosting)
                  .WithMany(j => j.JobPostingSkills)
                  .HasForeignKey(js => js.JobPostingId);

            entity.HasOne(js => js.Skill)
                  .WithMany(s => s.JobPostingSkills)
                  .HasForeignKey(js => js.SkillId);
        });

        // ---------- JobApplication (User <-> JobPosting) ----------
        b.Entity<JobApplication>(entity =>
        {
            entity.HasOne(a => a.User)
                  .WithMany(u => u.JobApplications)
                  .HasForeignKey(a => a.UserId);

            entity.HasOne(a => a.JobPosting)
                  .WithMany(j => j.JobApplications)
                  .HasForeignKey(a => a.JobPostingId);

            entity.HasIndex(a => new { a.UserId, a.JobPostingId }).IsUnique();
        });

        // ---------- Analysis ----------
        b.Entity<Analysis>(entity =>
        {
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Analyses)
                  .HasForeignKey(a => a.UserId);

            entity.HasOne(a => a.Profile)
                  .WithMany(p => p.Analyses)
                  .HasForeignKey(a => a.ProfileId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.JobPosting)
                  .WithMany(j => j.Analyses)
                  .HasForeignKey(a => a.JobPostingId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(a => new { a.UserId, a.CreatedAt });
        });

        // ---------- AnalysisFeedback ----------
        b.Entity<AnalysisFeedback>()
            .HasOne(f => f.Analysis)
            .WithMany(a => a.Feedbacks)
            .HasForeignKey(f => f.AnalysisId);

        // ---------- Seed ----------
        b.SeedData();
    }
}