using JobOffers.Model.Enums;

namespace JobOffers.Model.Entities;

public class JobApplication
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public ApplicationStatus Status { get; set; }

    public int JobOfferId { get; set; }
    public JobOffer JobOffer { get; set; } = null!;

    public int ApplicantId { get; set; }
    public Applicant Applicant { get; set; } = null!;

    public List<Interview> Interviews { get; set; } = [];

    public JobApplication() { }

    public JobApplication(JobOffer jobOffer, Applicant applicant)
    {
        JobOffer = jobOffer;
        JobOfferId = jobOffer.Id;
        Applicant = applicant;
        ApplicantId = applicant.Id;
        CreatedAt = DateTime.UtcNow;
        Status = ApplicationStatus.Submitted;
    }

    public Interview ScheduleInterview(DateTime scheduledAt, Recruiter? interviewer = null)
    {
        var interview = new Interview(this, scheduledAt, interviewer);
        Interviews.Add(interview);

        if (Status == ApplicationStatus.Submitted)
        {
            Status = ApplicationStatus.InReview;
        }

        return interview;
    }

    public void Close(ApplicationStatus finalStatus)
    {
        if (finalStatus is not (ApplicationStatus.Rejected or ApplicationStatus.Offered))
        {
            throw new ArgumentException("Closing status must be Rejected or Offered.", nameof(finalStatus));
        }

        Status = finalStatus;
        ClosedAt = DateTime.UtcNow;
    }
}