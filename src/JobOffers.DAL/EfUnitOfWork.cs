using JobOffers.DAL.Interfaces;
using JobOffers.DAL.Repositories;
using JobOffers.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobOffers.DAL;

public sealed class EfUnitOfWork(JobOffersDbContext context) : IUnitOfWork, IDisposable
{
    public IRepository<JobOffer> JobOffers { get; } = new EfRepository<JobOffer>(
        context,
        q => q.Include(o => o.RequiredSkills)
            .Include(o => o.Recruiter)
            .Include(o => o.Applications));

    public IRepository<Applicant> Applicants { get; } = new EfRepository<Applicant>(
        context,
        q => q.Include(a => a.Contacts)
            .Include(a => a.Skills)
            .Include(a => a.Applications));

    public IRepository<Recruiter> Recruiters { get; } = new EfRepository<Recruiter>(
        context,
        q => q.Include(r => r.Contacts));

    public IRepository<JobApplication> Applications { get; } = new EfRepository<JobApplication>(
        context,
        q => q.Include(a => a.JobOffer)
            .Include(a => a.Applicant)
            .Include(a => a.Interviews));

    public IRepository<Skill> Skills { get; } = new EfRepository<Skill>(context);

    public IRepository<Interview> Interviews { get; } = new EfRepository<Interview>(
        context,
        q => q.Include(i => i.JobApplication)
            .Include(i => i.Interviewer));

    public int SaveChanges() => context.SaveChanges();

    public void Dispose() => context.Dispose();
}