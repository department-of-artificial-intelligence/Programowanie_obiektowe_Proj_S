namespace Projekt.Services.Platnosc;

using Projekt.Models;
using Projekt.Models.Enums;

public class PlatnoscDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public StatusPlatnosci Status { get; set; }
    public TypPlatnosci Type { get; set; }
}

public class CreatePlatnoscDto
{
    public int LessonId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public TypPlatnosci Type { get; set; }
}

public static class PlatnoscMapper
{
    public static PlatnoscDto ToDto(Platnosc p) => new()
    {
        Id = p.Id,
        LessonId = p.LessonId,
        Amount = p.Amount,
        Date = p.Date,
        Status = p.Status,
        Type = p.Type
    };

    public static Platnosc ToEntity(CreatePlatnoscDto d, StatusPlatnosci status) => new()
    {
        LessonId = d.LessonId,
        Amount = d.Amount,
        Date = d.Date,
        Type = d.Type,
        Status = status
    };
}