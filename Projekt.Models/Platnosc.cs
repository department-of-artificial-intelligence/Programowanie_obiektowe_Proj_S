using Projekt.Models.Enums;

namespace Projekt.Models;

public class Platnosc
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public StatusPlatnosci Status { get; set; }
    public TypPlatnosci Type { get; set; }

    public int LessonId { get; set; }
}