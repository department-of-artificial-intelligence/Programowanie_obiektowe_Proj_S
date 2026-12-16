using JobOffers.Model.Entities;
using JobOffers.Model.Enums;

namespace JobOffers.Model.Extensions;

public static class JobApplicationExtensions
{
    public static IEnumerable<JobApplication> WhereActive(this IEnumerable<JobApplication> applications) =>
        applications.Where(a => a.ClosedAt is null && a.Status is ApplicationStatus.Submitted
            or ApplicationStatus.InReview);

    public static IEnumerable<JobApplication> WhereStatus(this IEnumerable<JobApplication> applications,
        ApplicationStatus status) =>
        applications.Where(a => a.Status == status);

    public static TimeSpan GetDuration(this JobApplication application) =>
        (application.ClosedAt ?? DateTime.UtcNow) - application.CreatedAt;
}