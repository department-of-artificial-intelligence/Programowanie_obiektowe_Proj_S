using JobOffers.Model.Enums;

namespace JobOffers.DTO;

public record ContactDto(int Id, ContactType Type, string Value, bool IsPrimary);

public record SkillDto(int Id, string Name, string Category);

public record JobOfferDto(
    int Id,
    string Title,
    string Location,
    int Salary,
    int RequiredExperience,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    string Description,
    string? RecruiterName,
    List<string> RequiredSkills,
    int ApplicationsCount);

public record ApplicantDto(
    int Id,
    string FullName,
    int Experience,
    bool Anonymized,
    List<ContactDto> Contacts,
    List<string> Skills,
    int ApplicationsCount);

public record JobApplicationDto(
    int Id,
    int JobOfferId,
    string JobOfferTitle,
    int ApplicantId,
    string ApplicantName,
    ApplicationStatus Status,
    DateTime CreatedAt,
    DateTime? ClosedAt,
    int InterviewsCount);

public record OfferApplicationStatsDto(
    int OfferId,
    string Title,
    int TotalApplications,
    int OfferedCount);