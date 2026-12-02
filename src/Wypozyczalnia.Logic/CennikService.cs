using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class CennikService : ICennikService {
    public decimal ObliczCene(Rower rower, TimeSpan czas) {
        int godziny = Math.Max((int)Math.Ceiling(czas.TotalHours), 1);
        return godziny * rower.CenaZaGodzine + rower.OplataDodatkowa;
    }
}