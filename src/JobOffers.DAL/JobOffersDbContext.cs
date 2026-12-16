using JobOffers.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobOffers.DAL;

public class JobOffersDbContext : DbContext
{
    public JobOffersDbContext(DbContextOptions<JobOffersDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People => Set<Person>();
    public DbSet<Applicant> Applicants => Set<Applicant>();
    public DbSet<Recruiter> Recruiters => Set<Recruiter>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<JobOffer> JobOffers => Set<JobOffer>();
    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<Interview> Interviews => Set<Interview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>()
            .HasMany(p => p.Contacts)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobOffer>()
            .HasMany(o => o.RequiredSkills)
            .WithMany(s => s.JobOffers);

        modelBuilder.Entity<Applicant>()
            .HasMany(a => a.Skills)
            .WithMany(s => s.Applicants);

        modelBuilder.Entity<JobOffer>()
            .HasOne(o => o.Recruiter)
            .WithMany()
            .HasForeignKey(o => o.RecruiterId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.JobOffer)
            .WithMany(o => o.Applications)
            .HasForeignKey(a => a.JobOfferId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.Applicant)
            .WithMany(ap => ap.Applications)
            .HasForeignKey(a => a.ApplicantId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasMany(a => a.Interviews)
            .WithOne(i => i.JobApplication)
            .HasForeignKey(i => i.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Interview>()
            .HasOne(i => i.Interviewer)
            .WithMany()
            .HasForeignKey(i => i.InterviewerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
