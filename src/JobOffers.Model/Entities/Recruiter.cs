using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public class Recruiter : Person
{
    public string Company { get; set; } = string.Empty;

    public override Role Role => Role.Recruiter;
}