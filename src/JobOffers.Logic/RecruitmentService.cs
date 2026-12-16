using JobOffers.DAL.Interfaces;
using JobOffers.DTO;
using JobOffers.Model.Entities;
using JobOffers.Model.Enums;
using JobOffers.Model.Extensions;

namespace JobOffers.Logic;

public class RecruitmentService(IUnitOfWork unitOfWork)
{
    public JobOfferDto AddJobOffer(JobOffer offer)
    {
        unitOfWork.JobOffers.Add(offer);
        unitOfWork.SaveChanges();
        return offer.ToDto();
    }

    public ApplicantDto AddApplicant(Applicant applicant)
    {
        unitOfWork.Applicants.Add(applicant);
        unitOfWork.SaveChanges();
        return applicant.ToDto();
    }

    public Recruiter AddRecruiter(Recruiter recruiter)
    {
        unitOfWork.Recruiters.Add(recruiter);
        unitOfWork.SaveChanges();
        return recruiter;
    }

    public SkillDto AddSkill(Skill skill)
    {
        unitOfWork.Skills.Add(skill);
        unitOfWork.SaveChanges();
        return skill.ToDto();
    }

    public JobApplicationDto Apply(int applicantId, int offerId)
    {
        var applicant = unitOfWork.Applicants.GetById(applicantId)
            ?? throw new KeyNotFoundException($"Applicant {applicantId} not found.");
        var offer = unitOfWork.JobOffers.GetById(offerId)
            ?? throw new KeyNotFoundException($"JobOffer {offerId} not found.");

        if (applicant.Anonymized)
        {
            throw new InvalidOperationException("Anonymized applicants cannot apply for job offers.");
        }

        var alreadyApplied = unitOfWork.Applications.GetAll()
            .Any(a => a.ApplicantId == applicantId && a.JobOfferId == offerId);
        if (alreadyApplied)
        {
            throw new InvalidOperationException("Applicant has already applied for this job offer.");
        }

        var application = new JobApplication(offer, applicant);
        unitOfWork.Applications.Add(application);
        offer.Applications.Add(application);
        applicant.Applications.Add(application);
        unitOfWork.SaveChanges();

        return application.ToDto();
    }

    public Interview ScheduleInterview(int applicationId, DateTime scheduledAt, int? interviewerId = null)
    {
        var application = unitOfWork.Applications.GetById(applicationId)
            ?? throw new KeyNotFoundException($"Application {applicationId} not found.");

        if (application.ClosedAt is not null)
        {
            throw new InvalidOperationException("Cannot schedule an interview for a closed application.");
        }

        Recruiter? interviewer = null;
        if (interviewerId.HasValue)
        {
            interviewer = unitOfWork.Recruiters.GetById(interviewerId.Value)
                ?? throw new KeyNotFoundException($"Recruiter {interviewerId.Value} not found.");
        }

        var interview = application.ScheduleInterview(scheduledAt, interviewer);
        unitOfWork.Interviews.Add(interview);
        unitOfWork.SaveChanges();
        return interview;
    }

    public JobApplicationDto CloseApplication(int applicationId, ApplicationStatus finalStatus)
    {
        var application = unitOfWork.Applications.GetById(applicationId)
            ?? throw new KeyNotFoundException($"Application {applicationId} not found.");

        application.Close(finalStatus);
        unitOfWork.Applications.Update(application);
        unitOfWork.SaveChanges();
        return application.ToDto();
    }

    public ApplicantDto AnonymizeApplicant(int applicantId)
    {
        var applicant = unitOfWork.Applicants.GetById(applicantId)
            ?? throw new KeyNotFoundException($"Applicant {applicantId} not found.");

        applicant.Anonymize();
        unitOfWork.Applicants.Update(applicant);
        unitOfWork.SaveChanges();
        return applicant.ToDto();
    }

    public List<JobOfferDto> GetAllOffers() =>
        unitOfWork.JobOffers.GetAll().Select(o => o.ToDto()).ToList();

    public List<ApplicantDto> GetAllApplicants() =>
        unitOfWork.Applicants.GetAll().Select(a => a.ToDto()).ToList();

    public List<JobApplicationDto> GetAllApplications() =>
        unitOfWork.Applications.GetAll().Select(a => a.ToDto()).ToList();

    public List<Recruiter> GetAllRecruiters() =>
        unitOfWork.Recruiters.GetAll().ToList();

    public List<SkillDto> GetAllSkills() =>
        unitOfWork.Skills.GetAll().Select(s => s.ToDto()).ToList();

    public List<JobOfferDto> GetMatchingOffersForApplicant(int applicantId)
    {
        var applicant = unitOfWork.Applicants.GetById(applicantId)
            ?? throw new KeyNotFoundException($"Applicant {applicantId} not found.");

        return unitOfWork.JobOffers.GetAll()
            .Where(offer => applicant.MatchesOffer(offer))
            .OrderByDescending(offer => offer.Salary)
            .Select(offer => offer.ToDto())
            .ToList();
    }
}
