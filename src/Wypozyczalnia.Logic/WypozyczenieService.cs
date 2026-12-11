using Microsoft.EntityFrameworkCore;
using Wypozyczalnia.DAL;
using Wypozyczalnia.DTO.Wypozyczenia;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Logic.Mapowanie;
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

    public WypozyczenieResult Wypozycz(int klientId, int rowerId, DateTime start, DateTime koniec)
    {
        var klient = _context.Klienci.Find(klientId)
            ?? throw new ArgumentException($"Nie ma klienta o ID {klientId}.");
        var rower = _context.Rowery.Find(rowerId)
            ?? throw new ArgumentException($"Nie ma roweru o ID {rowerId}.");
        if (!_rowerService.CzyDostepny(rower))
            throw new InvalidOperationException($"{rower.Nazwa} nie jest dostępny.");
        if (koniec <= start)
            throw new ArgumentException("Data końca musi być późniejsza niż startu.");

        _rowerService.ZmienStatus(rower, StatusRoweru.Wypozyczony);
        var wypozyczenie = new Wypozyczenie(klient, rower, start, koniec);
        _context.Wypozyczenia.Add(wypozyczenie);
        _context.SaveChanges();

        return wypozyczenie.ToResult();
    }

    public WypozyczenieResult Zakoncz(int wypozyczenieId) {
        var wypozyczenie = _context.Wypozyczenia
            .Include(w => w.Klient)
            .Include(w => w.Rower)
            .Include(w => w.Platnosc)
            .FirstOrDefault(w => w.Id == wypozyczenieId)
            ?? throw new ArgumentException($"Nie ma wypozyczenia o ID: {wypozyczenieId}");

        if (wypozyczenie.Zakonczone)
            throw new InvalidOperationException("Wypożyczenie jest już zakończone");

        wypozyczenie.DataKonca = DateTime.Now;
        wypozyczenie.Zakonczone = true;
        wypozyczenie.Platnosc.Kwota = _cennikService.ObliczCene(
            wypozyczenie.Rower, wypozyczenie.DataKonca - wypozyczenie.DataStart);
        wypozyczenie.Platnosc.CzyOplacona = true;

        _rowerService.ZmienStatus(wypozyczenie.Rower, StatusRoweru.Dostepny);

        _context.SaveChanges();
        return wypozyczenie.ToResult();
    }

    public List<WypozyczenieResult> PobierzWszystkie() {
        var wypozyczenia = _context.Wypozyczenia
            .AsNoTracking()
            .Include(w => w.Klient)
            .Include(w => w.Rower)
            .Include(w => w.Platnosc)
            .ToList();
        return wypozyczenia.Select(w=> w.ToResult()).ToList();
    }

    public List<WypozyczenieResult> PobierzAktywne() {
        var aktywne = _context.Wypozyczenia
            .AsNoTracking()
            .Include(w=> w.Klient)
            .Include(w => w.Rower)
            .Include(w=> w.Platnosc)
            .Where(w=> !w.Zakonczone).ToList();
        return aktywne.Select(w => w.ToResult()).ToList();
    }
}