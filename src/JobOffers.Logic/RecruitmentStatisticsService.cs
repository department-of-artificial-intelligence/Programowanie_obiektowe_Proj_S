using JobOffers.DAL.Interfaces;
using JobOffers.DTO;
using JobOffers.Model.Entities;
using JobOffers.Model.Enums;
using JobOffers.Model.Extensions;

namespace JobOffers.Logic;

public class RecruitmentStatisticsService(IUnitOfWork unitOfWork)
{
    public int GetTotalOffersCount() =>
        unitOfWork.JobOffers.GetAll().Count;

    public int GetOpenApplicationsCount() =>
        unitOfWork.Applications.GetAll().WhereActive().Count();

    public double GetAverageOfferedSalary()
    {
        var offers = unitOfWork.JobOffers.GetAll();
        return offers.Count == 0 ? 0 : offers.Average(o => o.Salary);
    }

    public JobOfferDto? GetHighestPaidOffer() =>
        unitOfWork.JobOffers.GetAll()
            .OrderByDescending(o => o.Salary)
            .FirstOrDefault()
            ?.ToDto();

    public List<ApplicantDto> GetTopExperiencedApplicants(int count) =>
        unitOfWork.Applicants.GetAll()
            .Where(a => !a.Anonymized)
            .OrderByDescending(a => a.Experience)
            .Take(count)
            .Select(a => a.ToDto())
            .ToList();

    public List<JobOfferDto> GetMatchingOffersForApplicant(Applicant applicant) =>
        unitOfWork.JobOffers.GetAll()
            .Where(offer => applicant.MatchesOffer(offer))
            .OrderByDescending(offer => offer.Salary)
            .Select(offer => offer.ToDto())
            .ToList();

    public Dictionary<ApplicationStatus, int> GetApplicationsCountByStatus() =>
        unitOfWork.Applications.GetAll()
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());

    public Dictionary<WorkMode, double> GetAverageSalaryByWorkMode() =>
        unitOfWork.JobOffers.GetAll()
            .GroupBy(o => o.WorkMode)
            .ToDictionary(g => g.Key,
                g => g.Average(o => o.Salary));

    public Dictionary<string, int> GetOffersCountByLocation() =>
        unitOfWork.JobOffers.GetAll()
            .Where(o => !string.IsNullOrWhiteSpace(o.Location))
            .GroupBy(o => o.Location, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key,
                g => g.Count(), StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, int> GetApplicantCountBySkill() =>
        unitOfWork.Applicants.GetAll()
            .Where(a => !a.Anonymized)
            .SelectMany(a => a.Skills)
            .GroupBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key,
                g => g.Count(), StringComparer.OrdinalIgnoreCase);

    public List<OfferApplicationStatsDto> GetApplicationStatsPerOffer() =>
        unitOfWork.Applications.GetAll()
            .GroupBy(a => new { a.JobOfferId, a.JobOffer.Title })
            .Select(g => new OfferApplicationStatsDto(
                g.Key.JobOfferId,
                g.Key.Title,
                g.Count(),
                g.Count(a => a.Status == ApplicationStatus.Offered)))
            .OrderByDescending(s => s.TotalApplications)
            .ToList();
}
