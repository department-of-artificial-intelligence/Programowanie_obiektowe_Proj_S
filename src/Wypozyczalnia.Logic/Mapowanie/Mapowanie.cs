using Wypozyczalnia.DTO.Klienci;
using Wypozyczalnia.DTO.Rowery;
using Wypozyczalnia.DTO.Wypozyczenia;
using Wypozyczalnia.Model;

namespace Wypozyczalnia.Logic.Mapowanie;

public static class Mapowanie {
    public static RowerResult ToResult(this Rower rower) => new RowerResult {
        Id = rower.Id,
        Nazwa = rower.Nazwa,
        CenaZaGodzine = rower.CenaZaGodzine,
        Typ = rower.GetType().Name,
        Status = rower.Status.ToString()
    };

    public static KlientResult ToResult(this Klient klient) => new KlientResult {
        Id = klient.Id,
        Imie = klient.Imie
    };

    public static WypozyczenieResult ToResult(this Wypozyczenie wypozyczenie) => new WypozyczenieResult {
        Id = wypozyczenie.Id,
        Klient = wypozyczenie.Klient.Imie,
        Rower = wypozyczenie.Rower.Nazwa,
        DataStart = wypozyczenie.DataStart,
        DataKonca = wypozyczenie.DataKonca,
        Zakonczone = wypozyczenie.Zakonczone,
        Kwota = wypozyczenie.Platnosc.Kwota
    };
}
