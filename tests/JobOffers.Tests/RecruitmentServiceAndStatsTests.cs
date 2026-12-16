using JobOffers.DAL;
using JobOffers.Logic;
using JobOffers.Model.Entities;
using JobOffers.Model.Enums;

namespace JobOffers.Tests;

public class RecruitmentServiceAndStatsTests
{
    [Fact]
    public void Service_ApplyAndWorkflow_UpdatesRepositoriesAndPreventsDuplicates()
    {
        var uow = new InMemoryUnitOfWork();
        var service = new RecruitmentService(uow);

        var offer = service.AddJobOffer(new JobOffer { Title = "Backend Dev", Salary = 10000 });
        var applicant = service.AddApplicant(new Applicant { FirstName = "Jan", LastName = "Nowak", Experience = 2 });

        var app = service.Apply(applicant.Id, offer.Id);
        Assert.Equal(ApplicationStatus.Submitted, app.Status);

        Assert.Throws<InvalidOperationException>(() => service.Apply(applicant.Id, offer.Id));

        service.ScheduleInterview(app.Id, DateTime.UtcNow.AddDays(1));
        var closed = service.CloseApplication(app.Id, ApplicationStatus.Offered);

        Assert.Equal(ApplicationStatus.Offered, closed.Status);
        Assert.NotNull(closed.ClosedAt);
        Assert.Throws<InvalidOperationException>(() => service.ScheduleInterview(app.Id, DateTime.UtcNow.AddDays(2)));
    }

    [Fact]
    public void StatisticsService_ComputesSimpleAndGroupedStats()
    {
        var uow = new InMemoryUnitOfWork();
        var service = new RecruitmentService(uow);
        var stats = new RecruitmentStatisticsService(uow);

        var csharp = new Skill { Name = "C#" };
        service.AddSkill(csharp);

        var o1 = service.AddJobOffer(new JobOffer { Title = "Remote .NET", Location = "Remote", WorkMode = WorkMode.Remote, Salary = 14000 });
        var o2 = service.AddJobOffer(new JobOffer { Title = "Office .NET", Location = "Warsaw", WorkMode = WorkMode.Office, Salary = 10000 });

        var a1 = service.AddApplicant(new Applicant { FirstName = "A", LastName = "1", Experience = 5, Skills = [csharp] });
        var a2 = service.AddApplicant(new Applicant { FirstName = "B", LastName = "2", Experience = 2, Skills = [csharp] });

        var app1 = service.Apply(a1.Id, o1.Id);
        service.Apply(a2.Id, o1.Id);
        service.CloseApplication(app1.Id, ApplicationStatus.Offered);

        Assert.Equal(2, stats.GetTotalOffersCount());
        Assert.Equal(1, stats.GetOpenApplicationsCount());
        Assert.Equal(12000, stats.GetAverageOfferedSalary());
        Assert.Equal(o1.Id, stats.GetHighestPaidOffer()?.Id);
        Assert.Equal(a1.Id, stats.GetTopExperiencedApplicants(1)[0].Id);

        var byStatus = stats.GetApplicationsCountByStatus();
        Assert.Equal(1, byStatus[ApplicationStatus.Offered]);
        Assert.Equal(1, byStatus[ApplicationStatus.Submitted]);

        var avgByMode = stats.GetAverageSalaryByWorkMode();
        Assert.Equal(14000, avgByMode[WorkMode.Remote]);
        Assert.Equal(10000, avgByMode[WorkMode.Office]);

        var perOffer = stats.GetApplicationStatsPerOffer();
        Assert.Single(perOffer);
        Assert.Equal(2, perOffer[0].TotalApplications);
        Assert.Equal(1, perOffer[0].OfferedCount);
    }
}
