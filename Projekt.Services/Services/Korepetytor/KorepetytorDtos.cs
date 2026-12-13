using Projekt.Models;

namespace Projekt.Services.Korepetytor;

public class TerminDto
{
    public DayOfWeek Day { get; set; }
    public TimeSpan From { get; set; }
    public TimeSpan To { get; set; }
}

public class KorepetytorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public int PrzedmiotId { get; set; }
    public string PrzedmiotName { get; set; } = "";
    public List<TerminDto> AvailableDates { get; set; } = new();
}

public class CreateKorepetytorDto
{
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public int PrzedmiotId { get; set; }
}

public static class KorepetytorMapper
{
    public static KorepetytorDto ToDto(Models.Korepetytor k) => new()
    {
        Id = k.Id, Name = k.Name, Surname = k.Surname, Email = k.Email,
        HourlyRate = k.HourlyRate,
        PrzedmiotId = k.Przedmiot.Id, PrzedmiotName = k.Przedmiot.Name,
        AvailableDates = k.AvailableDates
            .Select(t => new TerminDto { Day = t.Day, From = t.From, To = t.To })
            .ToList()
    };

    public static Models.Korepetytor ToEntity(CreateKorepetytorDto d, Przedmiot p) =>
        new(d.Name, d.Surname, d.Email, d.HourlyRate, p);

    public static TerminDostepnosci ToEntity(TerminDto d) => new(d.Day, d.From, d.To);
}