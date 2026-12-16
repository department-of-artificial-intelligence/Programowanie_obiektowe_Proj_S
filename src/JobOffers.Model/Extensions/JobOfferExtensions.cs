using JobOffers.Model.Entities;
using JobOffers.Model.Enums;

namespace JobOffers.Model.Extensions;

public static class JobOfferExtensions
{
    public static IEnumerable<JobOffer> WhereWorkMode(this IEnumerable<JobOffer> offers, WorkMode workMode) =>
        offers.Where(o => o.WorkMode == workMode);

    public static IEnumerable<JobOffer> WhereEmploymentType(this IEnumerable<JobOffer> offers,
        EmploymentType employmentType) =>
        offers.Where(o => o.EmploymentType == employmentType);

    public static IEnumerable<JobOffer> WhereMinSalary(this IEnumerable<JobOffer> offers, int minSalary) =>
        offers.Where(o => o.Salary >= minSalary);

    public static IEnumerable<JobOffer> WhereFitsExperience(this IEnumerable<JobOffer> offers,
        int applicantExperience) =>
        offers.Where(o => o.RequiredExperience <= applicantExperience);
}