using Wypozyczalnia.DTO.Statystyki;
using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic;

public class StatystykiWypozyczenService : IStatystykiWypozyczenService {
    public decimal LacznyPrzychod(IEnumerable<Wypozyczenie> wypozyczenia) =>
        wypozyczenia.Where(w => w.Zakonczone)
            .Sum(w => w.Platnosc.Kwota);

    // grupowanie
    public List<StatystykaKlienta> StatystykiKlientow(IEnumerable<Wypozyczenie> wypozyczenia) =>
        wypozyczenia.GroupBy(w => w.Klient)
            .Select(g => new StatystykaKlienta {
                Imie = g.Key.Imie,
                LiczbaWypozyczen = g.Count(),
                LacznaKwota = g.Where(w => w.Zakonczone).Sum(w => w.Platnosc.Kwota)
            })
        .ToList();
}