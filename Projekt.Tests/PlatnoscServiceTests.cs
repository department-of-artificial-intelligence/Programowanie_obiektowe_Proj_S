using Moq;
using Projekt.Models;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Platnosc;

namespace Projekt.Tests;

public class PlatnoscServiceTests
{
    private readonly Mock<IPlatnoscRepository> _payments = new();
    private readonly Mock<ILekcjaRepository> _lessons = new();

    private PlatnoscService CreateService()
    {
        var subject = new Przedmiot("Matematyka", default);
        var tutor = new Korepetytor("Anna", "Nowak", "anna@example.com", 80m, subject);
        var student = new Uczen("Jan", "Kowalski", "jan@example.com", default, new List<Ocena>());
        var lesson = new Lekcja(DateTime.Today, 60, default, 100m, tutor, subject,
            new List<Uczen> { student });

        _lessons.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(lesson);
        _payments.Setup(r => r.GetPaymentsByLessonIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new List<Platnosc>());

        return new PlatnoscService(_payments.Object, _lessons.Object);
    }

    [Theory]
    [InlineData(50, true)]
    [InlineData(100, true)]
    [InlineData(0, false)]
    [InlineData(101, false)]
    public async Task CreatePaymentAsync_ValidatesAmount(int amount, bool expected)
    {
        var service = CreateService();

        var result = await service.CreatePaymentAsync(new Platnosc { Amount = amount });

        Assert.Equal(expected, result);
        _payments.Verify(r => r.AddPaymentAsync(It.IsAny<Platnosc>()),
            expected ? Times.Once() : Times.Never());
    }
}