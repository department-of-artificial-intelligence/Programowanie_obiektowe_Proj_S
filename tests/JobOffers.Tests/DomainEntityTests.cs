using JobOffers.Model.Entities;
using JobOffers.Model.Enums;

namespace JobOffers.Tests;

public class DomainEntityTests
{
    [Fact]
    public void Applicant_Anonymize_MasksNameAndClearsContacts()
    {
        var applicant = new Applicant
        {
            FirstName = "Jan",
            LastName = "Nowak",
            Contacts = [new Contact { Type = ContactType.Email, Value = "jan@example.com", IsPrimary = true }]
        };

        applicant.Anonymize();

        Assert.True(applicant.Anonymized);
        Assert.Equal("Anonymous", applicant.FirstName);
        Assert.Equal("Applicant", applicant.LastName);
        Assert.Empty(applicant.Contacts);
    }

    [Fact]
    public void Person_Polymorphism_ReturnsCorrectRoleAndFullName()
    {
        Person applicant = new Applicant { FirstName = "Ala", LastName = "Kot" };
        Person recruiter = new Recruiter { FirstName = "Jan", LastName = "Kowalski", Company = "Acme" };

        Assert.Equal(Role.Applicant, applicant.Role);
        Assert.Equal("Ala Kot", applicant.GetFullName());
        Assert.Equal(Role.Recruiter, recruiter.Role);
        Assert.Equal("Jan Kowalski", recruiter.GetFullName());
    }

    [Fact]
    public void JobApplication_ScheduleInterview_MovesStatusToInReview()
    {
        var offer = new JobOffer { Id = 1, Title = "Dev" };
        var applicant = new Applicant { Id = 2, FirstName = "Jan", LastName = "Nowak" };
        var application = new JobApplication(offer, applicant);

        var interview = application.ScheduleInterview(DateTime.UtcNow.AddDays(1));

        Assert.Equal(ApplicationStatus.InReview, application.Status);
        Assert.Single(application.Interviews);
        Assert.Same(application, interview.JobApplication);
    }

    [Fact]
    public void JobApplication_Close_SetsStatusAndClosedAt()
    {
        var application = new JobApplication(new JobOffer(), new Applicant());

        application.Close(ApplicationStatus.Offered);

        Assert.Equal(ApplicationStatus.Offered, application.Status);
        Assert.NotNull(application.ClosedAt);
    }

    [Fact]
    public void JobApplication_Close_WithInvalidStatus_ThrowsArgumentException()
    {
        var application = new JobApplication(new JobOffer(), new Applicant());

        Assert.Throws<ArgumentException>(() => application.Close(ApplicationStatus.InReview));
    }
}
