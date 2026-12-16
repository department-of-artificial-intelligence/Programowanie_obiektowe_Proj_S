using JobOffers.DAL;
using JobOffers.Logic;
using JobOffers.Model.Entities;
using JobOffers.Model.Enums;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<JobOffersDbContext>()
    .UseSqlite("Data Source=joboffers.db")
    .Options;

using var dbContext = new JobOffersDbContext(options);
dbContext.Database.Migrate();

using var unitOfWork = new EfUnitOfWork(dbContext);
DataSeeder.Seed(unitOfWork);

var service = new RecruitmentService(unitOfWork);
var stats = new RecruitmentStatisticsService(unitOfWork);

while (true)
{
    Console.WriteLine("\nJob Offer Management");
    Console.WriteLine("1. List job offers");
    Console.WriteLine("2. List applicants");
    Console.WriteLine("3. List recruiters");
    Console.WriteLine("4. List applications");
    Console.WriteLine("5. Add recruiter");
    Console.WriteLine("6. Add applicant");
    Console.WriteLine("7. Add job offer");
    Console.WriteLine("8. Apply for an offer");
    Console.WriteLine("9. Schedule interview");
    Console.WriteLine("10. Close application");
    Console.WriteLine("11. Anonymize applicant");
    Console.WriteLine("12. Show statistics");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    var choice = Console.ReadLine()?.Trim();
    if (choice == "0")
    {
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                foreach (var o in service.GetAllOffers())
                {
                    Console.WriteLine($"[{o.Id}] {o.Title} | {o.Location} | {o.WorkMode} | {o.Salary} PLN | Exp: {o.RequiredExperience}+ yrs | Recruiter: {o.RecruiterName ?? "None"} | Skills: {string.Join(", ", o.RequiredSkills)} | Apps: {o.ApplicationsCount}");
                }
                break;

            case "2":
                foreach (var a in service.GetAllApplicants())
                {
                    var contacts = string.Join(", ", a.Contacts.Select(c => $"{c.Type}: {c.Value}"));
                    Console.WriteLine($"[{a.Id}] {a.FullName} | Exp: {a.Experience} yrs | Anonymized: {a.Anonymized} | Skills: {string.Join(", ", a.Skills)} | Contacts: {contacts}");
                }
                break;

            case "3":
                foreach (var r in service.GetAllRecruiters())
                {
                    var contacts = string.Join(", ", r.Contacts.Select(c => $"{c.Type}: {c.Value}"));
                    Console.WriteLine($"[{r.Id}] {r.GetFullName()} | Company: {r.Company} | Contacts: {contacts}");
                }
                break;

            case "4":
                foreach (var app in service.GetAllApplications())
                {
                    Console.WriteLine($"[{app.Id}] {app.ApplicantName} -> {app.JobOfferTitle} | Status: {app.Status} | Interviews: {app.InterviewsCount} | Created: {app.CreatedAt:yyyy-MM-dd}");
                }
                break;

            case "5":
                Console.Write("First name: ");
                var rFirst = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Last name: ");
                var rLast = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Company: ");
                var company = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Email (optional): ");
                var rEmail = Console.ReadLine()?.Trim();

                var newRecruiter = new Recruiter
                {
                    FirstName = rFirst,
                    LastName = rLast,
                    Company = company
                };
                if (!string.IsNullOrWhiteSpace(rEmail))
                {
                    newRecruiter.Contacts.Add(new Contact { Type = ContactType.Email, Value = rEmail, IsPrimary = true });
                }

                var addedRecruiter = service.AddRecruiter(newRecruiter);
                Console.WriteLine($"Added recruiter [{addedRecruiter.Id}] {addedRecruiter.GetFullName()}.");
                break;

            case "6":
                Console.Write("First name: ");
                var aFirst = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Last name: ");
                var aLast = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Experience (years): ");
                var exp = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Email (optional): ");
                var aEmail = Console.ReadLine()?.Trim();

                var newApplicant = new Applicant
                {
                    FirstName = aFirst,
                    LastName = aLast,
                    Experience = exp
                };
                if (!string.IsNullOrWhiteSpace(aEmail))
                {
                    newApplicant.Contacts.Add(new Contact { Type = ContactType.Email, Value = aEmail, IsPrimary = true });
                }

                var addedApplicant = service.AddApplicant(newApplicant);
                Console.WriteLine($"Added applicant [{addedApplicant.Id}] {addedApplicant.FullName}.");
                break;

            case "7":
                Console.Write("Title: ");
                var title = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Location: ");
                var location = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Salary (PLN): ");
                var salary = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Required experience (years): ");
                var reqExp = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Work mode (0=Office, 1=Remote, 2=Hybrid): ");
                var workMode = Enum.Parse<WorkMode>(Console.ReadLine() ?? "0");
                Console.Write("Employment type (0=FullTime, 1=PartTime): ");
                var empType = Enum.Parse<EmploymentType>(Console.ReadLine() ?? "0");
                Console.Write("Recruiter ID (optional, press Enter to skip): ");
                var recInput = Console.ReadLine()?.Trim();
                int? recruiterId = int.TryParse(recInput, out var parsedRecId) ? parsedRecId : null;

                var addedOffer = service.AddJobOffer(new JobOffer
                {
                    Title = title,
                    Location = location,
                    Salary = salary,
                    RequiredExperience = reqExp,
                    WorkMode = workMode,
                    EmploymentType = empType,
                    RecruiterId = recruiterId
                });
                Console.WriteLine($"Added job offer [{addedOffer.Id}] {addedOffer.Title}.");
                break;

            case "8":
                Console.Write("Applicant ID: ");
                var applicantId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Job Offer ID: ");
                var offerId = int.Parse(Console.ReadLine() ?? "0");
                var createdApp = service.Apply(applicantId, offerId);
                Console.WriteLine($"Created application [{createdApp.Id}] ({createdApp.Status}).");
                break;

            case "9":
                Console.Write("Application ID: ");
                var appId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Interviewer (Recruiter) ID (optional, press Enter to skip): ");
                var intInput = Console.ReadLine()?.Trim();
                int? interviewerId = int.TryParse(intInput, out var parsedIntId) ? parsedIntId : null;
                var interview = service.ScheduleInterview(appId, DateTime.UtcNow.AddDays(3), interviewerId);
                Console.WriteLine($"Scheduled interview [{interview.Id}] for {interview.ScheduledAt:yyyy-MM-dd HH:mm} UTC.");
                break;

            case "10":
                Console.Write("Application ID: ");
                var closeAppId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Final status (1 = Offered, 2 = Rejected): ");
                var statusChoice = Console.ReadLine()?.Trim();
                var finalStatus = statusChoice == "1" ? ApplicationStatus.Offered : ApplicationStatus.Rejected;
                var closed = service.CloseApplication(closeAppId, finalStatus);
                Console.WriteLine($"Application [{closed.Id}] closed as {closed.Status}.");
                break;

            case "11":
                Console.Write("Applicant ID to anonymize: ");
                var anonId = int.Parse(Console.ReadLine() ?? "0");
                var anon = service.AnonymizeApplicant(anonId);
                Console.WriteLine($"Applicant [{anon.Id}] is now: {anon.FullName} (Anonymized={anon.Anonymized}).");
                break;

            case "12":
                PrintStatistics(stats);
                break;

            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void PrintStatistics(RecruitmentStatisticsService stats)
{
    Console.WriteLine($"\nTotal offers: {stats.GetTotalOffersCount()}");
    Console.WriteLine($"Open applications: {stats.GetOpenApplicationsCount()}");
    Console.WriteLine($"Average salary: {stats.GetAverageOfferedSalary():F2} PLN");

    var highest = stats.GetHighestPaidOffer();
    if (highest is not null)
    {
        Console.WriteLine($"Highest paid offer: {highest.Title} ({highest.Salary} PLN)");
    }

    Console.WriteLine("\nApplications by status:");
    foreach (var kv in stats.GetApplicationsCountByStatus())
    {
        Console.WriteLine($"  {kv.Key}: {kv.Value}");
    }

    Console.WriteLine("\nAverage salary by work mode:");
    foreach (var kv in stats.GetAverageSalaryByWorkMode())
    {
        Console.WriteLine($"  {kv.Key}: {kv.Value:F2} PLN");
    }

    Console.WriteLine("\nApplications per offer:");
    foreach (var s in stats.GetApplicationStatsPerOffer())
    {
        Console.WriteLine($"  [{s.OfferId}] {s.Title}: {s.TotalApplications} total ({s.OfferedCount} offered)");
    }
}
