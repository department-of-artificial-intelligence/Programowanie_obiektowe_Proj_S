namespace Projekt.Services.Statistics;

using Projekt.Models;
using Projekt.Models.Enums;

public class SimpleStatistics
{
    public int CountLessons(IEnumerable<Lekcja> lessons, StatusLekcji status) =>
        lessons.Count(l => l.Status == status);

    public decimal AverageLessonCost(IEnumerable<Lekcja> lessons) =>
        lessons.Select(l => l.Cost).DefaultIfEmpty().Average();

    public decimal TotalIncome(IEnumerable<Platnosc> payments) =>
        payments.Where(p => p.Status == StatusPlatnosci.Zrealizowana)
                .Sum(p => p.Amount);

    public double AverageGrade(Uczen student) =>
        student.Oceny.Select(o => o.NumericGrade).DefaultIfEmpty().Average();

    public Korepetytor? MostExpensiveTutor(IEnumerable<Korepetytor> tutors) =>
        tutors.MaxBy(t => t.HourlyRate);
}