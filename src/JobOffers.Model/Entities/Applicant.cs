using JobOffers.Model.Interfaces;
using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public class Applicant : Person, IAnonymizable
{
    public int Experience { get; set; }
    public bool Anonymized { get; set; }
    public List<Skill> Skills { get; set; } = [];
    public List<JobApplication> Applications { get; set; } = [];

    public override Role Role => Role.Applicant;

    public void Anonymize()
    {
        if (Anonymized)
        {
            return;
        }

        FirstName = "Anonymous";
        LastName = "Applicant";
        Contacts.Clear();
        Anonymized = true;
    }
}