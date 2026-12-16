namespace JobOffers.Model.Entities;

public class Interview
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool? Passed { get; set; }

    public int JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    public int? InterviewerId { get; set; }
    public Recruiter? Interviewer { get; set; }

    public Interview()
    {
    }

    public Interview(JobApplication jobApplication, DateTime scheduledAt, Recruiter? interviewer = null)
    {
        JobApplication = jobApplication;
        JobApplicationId = jobApplication.Id;
        ScheduledAt = scheduledAt;
        Interviewer = interviewer;
        InterviewerId = interviewer?.Id;
    }
}