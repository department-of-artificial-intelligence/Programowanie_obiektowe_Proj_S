using JobOffers.DAL.Interfaces;
using JobOffers.Model.Entities;
using JobOffers.Model.Enums;

namespace JobOffers.DAL;

public static class DataSeeder
{
    public static void Seed(IUnitOfWork unitOfWork)
    {
        if (unitOfWork.JobOffers.GetAll().Count > 0)
        {
            return;
        }

        var csharp = unitOfWork.Skills.Add(new Skill { Name = "C#", Category = "Backend" });
        var sql = unitOfWork.Skills.Add(new Skill { Name = "SQL", Category = "Database" });
        var react = unitOfWork.Skills.Add(new Skill { Name = "React", Category = "Frontend" });

        var recruiter = unitOfWork.Recruiters.Add(new Recruiter
        {
            FirstName = "Andrew",
            LastName = "Andreichikov",
            Company = "TechCorp",
            Contacts = [new Contact { Type = ContactType.Email, Value = "andrew@example.com", IsPrimary = true }]
        });

        var offer1 = unitOfWork.JobOffers.Add(new JobOffer
        {
            Title = "Junior .NET Developer",
            Location = "Warsaw",
            Salary = 9000,
            RequiredExperience = 1,
            EmploymentType = EmploymentType.FullTime,
            WorkMode = WorkMode.Hybrid,
            Description = "Backend APIs in .NET",
            Recruiter = recruiter,
            RecruiterId = recruiter.Id,
            RequiredSkills = [csharp, sql]
        });

        var offer2 = unitOfWork.JobOffers.Add(new JobOffer
        {
            Title = "Fullstack Engineer",
            Location = "Remote",
            Salary = 15000,
            RequiredExperience = 3,
            EmploymentType = EmploymentType.FullTime,
            WorkMode = WorkMode.Remote,
            Description = ".NET + React",
            Recruiter = recruiter,
            RecruiterId = recruiter.Id,
            RequiredSkills = [csharp, react]
        });

        var applicant1 = unitOfWork.Applicants.Add(new Applicant
        {
            FirstName = "Vasyli",
            LastName = "Vasylevich",
            Experience = 2,
            Skills = [csharp, sql],
            Contacts = [new Contact { Type = ContactType.Email, Value = "vasyl.vasylevich@example.com", IsPrimary = true }]
        });

        var applicant2 = unitOfWork.Applicants.Add(new Applicant
        {
            FirstName = "Dmytro",
            LastName = "Koval",
            Experience = 4,
            Skills = [csharp, sql, react],
            Contacts = [new Contact { Type = ContactType.Phone, Value = "+40 500 600 700", IsPrimary = true }]
        });

        var app1 = new JobApplication(offer1, applicant1);
        unitOfWork.Applications.Add(app1);
        offer1.Applications.Add(app1);
        applicant1.Applications.Add(app1);

        var interview1 = app1.ScheduleInterview(DateTime.UtcNow.AddDays(2), recruiter);
        unitOfWork.Interviews.Add(interview1);

        var app2 = new JobApplication(offer2, applicant2);
        unitOfWork.Applications.Add(app2);
        offer2.Applications.Add(app2);
        applicant2.Applications.Add(app2);

        unitOfWork.SaveChanges();
    }
}
