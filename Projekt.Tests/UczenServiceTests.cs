using Projekt.Models;
using Projekt.Services.Uczen;
using Xunit;

namespace Projekt.Tests;

public class UczenServiceTests
{
    [Fact]
    public void AddGrade_AddsGradeToStudent()
    {
        var uczen = new Uczen("Jan", "Kowalski", "jan@example.com", default, new List<Ocena>());
        var ocena = new Ocena(5, "Sprawdzian");
        var service = new UczenService();

        service.AddGrade(uczen, ocena);

        Assert.Contains(ocena, uczen.Oceny);
    }
}