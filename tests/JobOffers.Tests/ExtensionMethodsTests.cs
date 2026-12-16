using JobOffers.Model.Entities;
using JobOffers.Model.Enums;
using JobOffers.Model.Extensions;

namespace JobOffers.Tests;

public class ExtensionMethodTests
{
    [Fact]
    public void ApplicantExtensions_MatchesOffer_ChecksExperienceSkillsAndAnonymization()
    {
        var csharp = new Skill { Id = 1, Name = "C#" };
        var sql = new Skill { Id = 2, Name = "SQL" };

        var offer = new JobOffer
        {
            Title = ".NET Dev",
            RequiredExperience = 2,
            RequiredSkills = [csharp, sql]
        };

        var applicant = new Applicant
        {
            Experience = 3,
            Skills = [csharp]
        };

        Assert.False(applicant.MatchesOffer(offer));
        Assert.Single(applicant.GetMissingSkills(offer));

        applicant.Skills.Add(sql);
        Assert.True(applicant.MatchesOffer(offer));

        applicant.Anonymize();
        Assert.False(applicant.MatchesOffer(offer));
    }

    [Fact]
    public void PersonExtensions_GetPrimaryContact_ReturnsPrimaryOrFirst()
    {
        var secondary = new Contact { Type = ContactType.Phone, Value = "123", IsPrimary = false };
        var primary = new Contact { Type = ContactType.Email, Value = "a@b.c", IsPrimary = true };

        var applicant = new Applicant { Contacts = [secondary, primary] };

        Assert.Same(primary, applicant.GetPrimaryContact());
    }

    [Fact]
    public void JobOfferExtensions_FilterCorrectly()
    {
        var offers = new List<JobOffer>
        {
            new() { WorkMode = WorkMode.Remote, Salary = 12000, RequiredExperience = 3 },
            new() { WorkMode = WorkMode.Office, Salary = 8000, RequiredExperience = 1 }
        };

        var filtered = offers
            .WhereWorkMode(WorkMode.Remote)
            .WhereMinSalary(10000)
            .WhereFitsExperience(3)
            .ToList();

        Assert.Single(filtered);
        Assert.Equal(12000, filtered[0].Salary);
    }

    [Fact]
    public void JobApplicationExtensions_WhereActive_ExcludesClosedApplications()
    {
        var openApp = new JobApplication(new JobOffer(), new Applicant());
        var closedApp = new JobApplication(new JobOffer(), new Applicant());
        closedApp.Close(ApplicationStatus.Rejected);

        var active = new[] { openApp, closedApp }.WhereActive().ToList();

        Assert.Single(active);
        Assert.Same(openApp, active[0]);
    }
}
