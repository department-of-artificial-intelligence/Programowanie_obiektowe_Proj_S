using JobOffers.DAL.Interfaces;
using JobOffers.DAL.Repositories;
using JobOffers.Model.Entities;

namespace JobOffers.DAL;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public IRepository<JobOffer> JobOffers { get; } =
        new InMemoryRepository<JobOffer>(e => e.Id, (e, id) => e.Id = id);

    public IRepository<Applicant> Applicants { get; } =
        new InMemoryRepository<Applicant>(e => e.Id, (e, id) => e.Id = id);

    public IRepository<Recruiter> Recruiters { get; } =
        new InMemoryRepository<Recruiter>(e => e.Id, (e, id) => e.Id = id);

    public IRepository<JobApplication> Applications { get; } =
        new InMemoryRepository<JobApplication>(e => e.Id, (e, id) => e.Id = id);

    public IRepository<Skill> Skills { get; } =
        new InMemoryRepository<Skill>(e => e.Id, (e, id) => e.Id = id);

    public IRepository<Interview> Interviews { get; } =
        new InMemoryRepository<Interview>(e => e.Id, (e, id) => e.Id = id);

    public int SaveChanges() => 0;
}