using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.DAL;
using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Logic.Interfaces;

namespace Wypozyczalnia.Logic;

public class StatystykiWypozyczenService : IStatystykiWypozyczenService {
    private readonly ApplicationDbContext _context;

    public StatystykiWypozyczenService(ApplicationDbContext context) { 
        _context = context;
    }

    public decimal LacznyPrzychod() =>
        _context.Platnosci
            .Where(p => p.CzyOplacona)
            .Sum(p => p.Kwota);

    // grupowanie
    public List<StatystykaKlienta> StatystykiKlientow()
    {
        var wypozyczenia = _context.Wypozyczenia
            .Include(w => w.Klient)
            .Include(w => w.Platnosc)
            .ToList();
        return wypozyczenia.GroupBy(w => w.Klient.Imie)
            .Select(g => new StatystykaKlienta
            {
                Imie = g.Key,
                LiczbaWypozyczen = g.Count(),
                LacznaKwota = g.Where(w => w.Zakonczone).Sum(w => w.Platnosc.Kwota)
            }).ToList();
    }
}