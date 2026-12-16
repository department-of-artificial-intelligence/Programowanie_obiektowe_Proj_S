using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public class JobOffer
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Salary { get; set; }
    public int RequiredExperience { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public WorkMode WorkMode { get; set; }
    public string Description { get; set; } = string.Empty;

    public int? RecruiterId { get; set; }
    public Recruiter? Recruiter { get; set; }

    public List<Skill> RequiredSkills { get; set; } = [];
    public List<JobApplication> Applications { get; set; } = [];
}