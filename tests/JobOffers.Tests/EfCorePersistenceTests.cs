using JobOffers.DAL;
using JobOffers.Logic;
using JobOffers.Model.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace JobOffers.Tests;

public class EfCorePersistenceTests
{
    private static (SqliteConnection Connection, JobOffersDbContext Context) CreateMigratedSqliteContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<JobOffersDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new JobOffersDbContext(options);
        context.Database.Migrate();
        return (connection, context);
    }

    [Fact]
    public void EfUnitOfWork_MigrateAndSeed_PersistsAndQueriesAcrossContexts()
    {
        var (connection, seedContext) = CreateMigratedSqliteContext();
        using (connection)
        {
            using (seedContext)
            using (var uow = new EfUnitOfWork(seedContext))
            {
                DataSeeder.Seed(uow);
                DataSeeder.Seed(uow);
            }

            var verifyOptions = new DbContextOptionsBuilder<JobOffersDbContext>()
                .UseSqlite(connection)
                .Options;

            using var verifyContext = new JobOffersDbContext(verifyOptions);
            using var verifyUow = new EfUnitOfWork(verifyContext);
            var service = new RecruitmentService(verifyUow);
            var stats = new RecruitmentStatisticsService(verifyUow);

            Assert.Equal(2, stats.GetTotalOffersCount());
            Assert.Equal(2, stats.GetOpenApplicationsCount());
            Assert.Equal(2, service.GetAllApplicants().Count);
            Assert.Equal(2, service.GetAllApplications().Count);

            var appToClose = service.GetAllApplications().First(a => a.Status == ApplicationStatus.Submitted);
            var closed = service.CloseApplication(appToClose.Id, ApplicationStatus.Offered);
            Assert.Equal(ApplicationStatus.Offered, closed.Status);

            var applicant = service.GetAllApplicants().First();
            var anonymized = service.AnonymizeApplicant(applicant.Id);
            Assert.True(anonymized.Anonymized);
            Assert.Empty(anonymized.Contacts);
        }
    }
}
