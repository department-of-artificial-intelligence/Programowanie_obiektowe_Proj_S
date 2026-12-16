namespace JobOffers.Model.Entities;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<JobOffer> JobOffers { get; set; } = [];
    public List<Applicant> Applicants { get; set; } = [];
}