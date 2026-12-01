using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class StatystykiRowerowService : IStatystykiRowerowService {
    public int LiczbaDostepnych(IEnumerable<Rower> rowery) =>
        rowery.Count(r => r.Status == StatusRoweru.Dostepny);
    
    public decimal SredniaCenaZaGodzine(IEnumerable<Rower> rowery) =>
        rowery.Any() ? rowery.Average(r => r.CenaZaGodzine) : 0m;

    public Rower? NajdrozszyRower(IEnumerable<Rower> rowery) =>
        rowery.OrderByDescending(r => r.CenaZaGodzine)
            .FirstOrDefault();

    public List<Rower> DostepneTanszeNiz(IEnumerable<Rower> rowery, decimal maksCena) =>
        rowery.Where(r => r.Status == StatusRoweru.Dostepny && r.CenaZaGodzine <= maksCena)
            .OrderBy(r => r.CenaZaGodzine)
            .ToList();

    // grupowanie
    public List<StatystykaTypuRoweru> StatystykiTypow(IEnumerable<Rower> rowery) =>
        rowery.GroupBy(r => r.GetType().Name)
            .Select(g => new StatystykaTypuRoweru {
                Typ = g.Key,
                Liczba = g.Count(),
                MinCena = g.Min(r => r.CenaZaGodzine),
                MaxCena = g.Max(r => r.CenaZaGodzine),
                SredniaCena = g.Average(r => r.CenaZaGodzine)
            })
        .ToList();
}