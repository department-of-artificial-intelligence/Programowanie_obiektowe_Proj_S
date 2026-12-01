using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class CennikService : ICennikService {
    public decimal ObliczCene(Rower rower, TimeSpan czas) {
        int godziny = (int)Math.Ceiling(czas.TotalHours);
        return godziny * rower.CenaZaGodzine + rower.OplataDodatkowa;
    }
}