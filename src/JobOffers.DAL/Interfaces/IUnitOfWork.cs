using JobOffers.Model.Entities;

namespace JobOffers.DAL.Interfaces;

public interface IUnitOfWork
{
    IRepository<JobOffer> JobOffers { get; }
    IRepository<Applicant> Applicants { get; }
    IRepository<Recruiter> Recruiters { get; }
    IRepository<JobApplication> Applications { get; }
    IRepository<Skill> Skills { get; }
    IRepository<Interview> Interviews { get; }

    int SaveChanges();
}