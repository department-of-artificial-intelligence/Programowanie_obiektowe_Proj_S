using JobOffers.Model.Entities;

namespace JobOffers.Model.Extensions;

public static class ApplicantExtensions
{
    public static Contact? GetPrimaryContact(this Person person) =>
        person.Contacts.FirstOrDefault(c => c.IsPrimary) ?? person.Contacts.FirstOrDefault();

    public static bool HasSkill(this Applicant applicant, string skillName) =>
        applicant.Skills.Any(s => string.Equals(s.Name, skillName, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<Skill> GetMissingSkills(this Applicant applicant, JobOffer offer) =>
        offer.RequiredSkills.Where(req => !applicant.HasSkill(req.Name));

    public static bool MatchesOffer(this Applicant applicant, JobOffer offer) =>
        !applicant.Anonymized &&
        applicant.Experience >= offer.RequiredExperience &&
        !applicant.GetMissingSkills(offer).Any();
}