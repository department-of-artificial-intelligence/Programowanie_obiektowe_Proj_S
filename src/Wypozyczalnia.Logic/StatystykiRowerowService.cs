using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.DAL;
using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Logic.Mapowanie;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class StatystykiRowerowService : IStatystykiRowerowService {
    private readonly ApplicationDbContext _context;

    public StatystykiRowerowService(ApplicationDbContext context) {
        _context = context;
    }

    public int LiczbaDostepnych() =>
        _context.Rowery.Count(r => r.Status == StatusRoweru.Dostepny);

    public decimal SredniaCenaZaGodzine() =>
        _context.Rowery.Any() ? _context.Rowery.Average(r => r.CenaZaGodzine) : 0m;

    public RowerResult? NajdrozszyRower() =>
        _context.Rowery
            .OrderByDescending(r => r.CenaZaGodzine)
            .FirstOrDefault()?.ToResult();

    // grupowanie
    public List<StatystykaTypuRoweru> StatystykiTypow()
    {
        var rowery = _context.Rowery.ToList();
        return rowery.GroupBy(r => r.GetType().Name)
            .Select(g => new StatystykaTypuRoweru
            {
                Typ = g.Key,
                Liczba = g.Count(),
                MinCena = g.Min(x => x.CenaZaGodzine),
                MaxCena = g.Max(x => x.CenaZaGodzine),
                SredniaCena = g.Average(x => x.CenaZaGodzine)
            }).ToList();
    }
}