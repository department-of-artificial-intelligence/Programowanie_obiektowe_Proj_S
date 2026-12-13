namespace Projekt.Services.Statistics;

using Projekt.Models;
using Projekt.Models.Enums;

public class GroupStatistics
{
    public Dictionary<string, int> LessonsPerSubject(IEnumerable<Lekcja> lessons) =>
        lessons.GroupBy(l => l.Subject.Name)
               .ToDictionary(g => g.Key, g => g.Count());

    public List<(string Tutor, int Lessons, int Minutes, decimal TotalCost)> TutorSummary(
        IEnumerable<Lekcja> lessons) =>
        lessons.Where(l => l.Status != StatusLekcji.Odwolana)
               .GroupBy(l => l.Tutor.Id)
               .Select(g => (
                   Tutor: $"{g.First().Tutor.Name} {g.First().Tutor.Surname}",
                   Lessons: g.Count(),
                   Minutes: g.Sum(l => l.TimeInMinutes),
                   TotalCost: g.Sum(l => l.Cost)))
               .OrderByDescending(x => x.TotalCost)
               .ToList();

    public Dictionary<PoziomNauczania, double> AverageGradePerLevel(
        IEnumerable<Uczen> students) =>
        students.GroupBy(s => s.PoziomNauczania)
                .Where(g => g.SelectMany(s => s.Oceny).Any())
                .ToDictionary(
                    g => g.Key,
                    g => g.SelectMany(s => s.Oceny).Average(o => o.NumericGrade));

    public Dictionary<(int Year, int Month), decimal> IncomePerMonth(
        IEnumerable<Platnosc> payments) =>
        payments.Where(p => p.Status == StatusPlatnosci.Zrealizowana)
                .GroupBy(p => (p.Date.Year, p.Date.Month))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
}