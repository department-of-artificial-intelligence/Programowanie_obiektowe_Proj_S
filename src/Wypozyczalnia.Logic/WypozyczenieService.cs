using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.DAL;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class WypozyczenieService : IWypozyczenieService
{
    private readonly ApplicationDbContext _context;
    private readonly IRowerService _rowerService;
    private readonly ICennikService _cennikService;

    public WypozyczenieService(ApplicationDbContext context, IRowerService rowerService, ICennikService cennikService)
    {
        _rowerService = rowerService;
        _cennikService = cennikService;
        _context = context;
    }

    public Wypozyczenie Wypozycz(Klient klient, Rower rower, DateTime start,
        DateTime koniec) {
        if (!_rowerService.CzyDostepny(rower))
            throw new InvalidOperationException($"{rower.Nazwa} nie dostępny");
        if (koniec <= start)
            throw new ArgumentException("Data konca musi byc późniejsza niż startu.");
        _rowerService.ZmienStatus(rower, StatusRoweru.Wypozyczony);
        var wypozyczenie = new Wypozyczenie(klient, rower, start, koniec);

        _context.Wypozyczenia.Add(wypozyczenie);
        _context.SaveChanges();
        return wypozyczenie;
    }

    public void Przedluz(Wypozyczenie wypozyczenie, int liczbaGodzin)
    {
        if(wypozyczenie.Zakonczone)
            throw new InvalidOperationException("Nie można przedłużyć zakończonego wypożyczenia!");
        if (liczbaGodzin <= 0)
            throw new ArgumentException("Liczba godzin musi być większa niż 0");
        wypozyczenie.DataKonca = wypozyczenie.DataKonca.AddHours(liczbaGodzin);
        _context.SaveChanges();
    }

    public void Zakoncz(Wypozyczenie wypozyczenie)
    {
        if (wypozyczenie.Zakonczone)
            throw new InvalidOperationException("Już zakończone");

        wypozyczenie.DataKonca = DateTime.Now;
        wypozyczenie.Zakonczone = true;
        wypozyczenie.Platnosc.Kwota = _cennikService.ObliczCene(
            wypozyczenie.Rower, wypozyczenie.DataKonca - wypozyczenie.DataStart);
        wypozyczenie.Platnosc.CzyOplacona = true;

        _rowerService.ZmienStatus(wypozyczenie.Rower, StatusRoweru.Dostepny);

        _context.SaveChanges();
    }

    public List<Wypozyczenie> PobierzWszystkie() {
        return _context.Wypozyczenia
            .Include(w => w.Klient)
            .Include(w => w.Rower)
            .Include(w => w.Platnosc)
            .ToList();
    }

    public List<Wypozyczenie> PobierzAktywne() {
        return PobierzWszystkie().Where(w => !w.Zakonczone).ToList();
    }
}