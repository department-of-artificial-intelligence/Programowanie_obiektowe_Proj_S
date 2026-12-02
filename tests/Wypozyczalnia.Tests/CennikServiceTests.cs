using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Tests;

public class CennikServiceTests
{
    private readonly ICennikService _cennikService;

    public CennikServiceTests(ICennikService cennikService) {
        _cennikService = cennikService;
    }

    [Fact]
    public void ObliczCene_90Minut() {
        var rower = new RowerMiejski("Test", 10m);
        decimal cena = _cennikService.ObliczCene(rower, TimeSpan.FromMinutes(90));
        Assert.Equal(20m, cena);
    }

    [Fact]
    public void ObliczCene_RowerElektryczny() {
        var rower = new RowerElektryczny("Test", 10m);
        decimal cena = _cennikService.ObliczCene(rower, TimeSpan.FromHours(2));
        Assert.Equal(25m, cena);
    }

    [Fact]
    public void ObliczCene_ZeroMinut() {
        var rower = new RowerMiejski("Test", 10m);
        decimal cena = _cennikService.ObliczCene(rower, TimeSpan.Zero);
        Assert.Equal(10m, cena);
    }
}
