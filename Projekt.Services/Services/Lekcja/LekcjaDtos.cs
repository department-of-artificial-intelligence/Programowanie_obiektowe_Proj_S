namespace Projekt.Services.Lekcja;

using Projekt.Models;
using Projekt.Models.Enums;

public class LekcjaDto
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public int TimeInMinutes { get; set; }
    public StatusLekcji Status { get; set; }
    public decimal Cost { get; set; }
    public int TutorId { get; set; }
    public string TutorName { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public List<int> StudentIds { get; set; } = new();
}

public class CreateLekcjaDto
{
    public DateTime StartDate { get; set; }
    public int TimeInMinutes { get; set; }
    public decimal Cost { get; set; }
    public int TutorId { get; set; }
    public int SubjectId { get; set; }
    public List<int> StudentIds { get; set; } = new();
}

public static class LekcjaMapper
{
    public static LekcjaDto ToDto(Lekcja l) => new()
    {
        Id = l.Id,
        StartDate = l.StartDate,
        TimeInMinutes = l.TimeInMinutes,
        Status = l.Status,
        Cost = l.Cost,
        TutorId = l.Tutor.Id,
        TutorName = $"{l.Tutor.Name} {l.Tutor.Surname}",
        SubjectName = l.Subject.Name,
        StudentIds = l.Students.Select(s => s.Id).ToList()
    };
}