using JobOffers.Model.Entities;

namespace JobOffers.DTO;

public static class DtoMappings
{
    public static ContactDto ToDto(this Contact contact) =>
        new(contact.Id, contact.Type, contact.Value, contact.IsPrimary);

    public static SkillDto ToDto(this Skill skill) =>
        new(skill.Id, skill.Name, skill.Category);

    public static JobOfferDto ToDto(this JobOffer offer) =>
        new(
            offer.Id,
            offer.Title,
            offer.Location,
            offer.Salary,
            offer.RequiredExperience,
            offer.EmploymentType,
            offer.WorkMode,
            offer.Description,
            offer.Recruiter?.GetFullName(),
            offer.RequiredSkills.Select(s => s.Name).ToList(),
            offer.Applications.Count);

    public static ApplicantDto ToDto(this Applicant applicant) =>
        new(
            applicant.Id,
            applicant.GetFullName(),
            applicant.Experience,
            applicant.Anonymized,
            applicant.Contacts.Select(c => c.ToDto()).ToList(),
            applicant.Skills.Select(s => s.Name).ToList(),
            applicant.Applications.Count);

    public static JobApplicationDto ToDto(this JobApplication application) =>
        new(
            application.Id,
            application.JobOfferId,
            application.JobOffer.Title,
            application.ApplicantId,
            application.Applicant.GetFullName(),
            application.Status,
            application.CreatedAt,
            application.ClosedAt,
            application.Interviews.Count);
}