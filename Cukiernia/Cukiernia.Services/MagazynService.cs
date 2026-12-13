#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Cukiernia.DAL;
using Cukiernia.Model;

namespace Cukiernia.Services;

public class MagazynService
{
    private readonly Magazyn _magazyn;
    private int _kolejneIdDostawy = 1;

    public MagazynService() : this(Magazyn.Instance) { }

    public MagazynService(Magazyn magazyn)
    {
        _magazyn = magazyn ?? throw new ArgumentNullException(nameof(magazyn));
    }

    public void InicjalizujDaneStartowe()
    {
        if (_magazyn.Skladniki.Any() || _magazyn.Dostawy.Any())
        {
            return;
        }

        var startoweSkladniki = new List<Skladnik>
        {
            new Skladnik(1, "Ser", 10, 15.0m),
            new Skladnik(2, "Cukier", 20, 5.0m),
            new Skladnik(3, "Jabłka", 25, 2.0m),
            new Skladnik(4, "Mąka", 15, 3.0m)
        };

        var dostawa = new Dostawa(PobierzKolejneIdDostawy(), "Hurtownia Start", startoweSkladniki, DateTime.Now);
        NowaDostawa(dostawa);
    }

    public List<Skladnik> SprawdzZawartosc()
    {
        return _magazyn.Skladniki.OrderBy(s => s.Ilosc).ToList();
    }

    public (bool Sukces, string Komunikat, Dostawa? Dostawa) NowaDostawa(Dostawa? dostawa)
    {
        if (dostawa == null)
        {
            return (false, "Dostawa nie może być pusta.", null);
        }

        if (string.IsNullOrWhiteSpace(dostawa.Dostawca))
        {
            return (false, "Nazwa dostawcy nie może być pusta.", null);
        }

        if (dostawa.Skladniki == null || !dostawa.Skladniki.Any())
        {
            return (false, "Dostawa musi zawierać co najmniej jeden składnik.", null);
        }

        foreach (var s in dostawa.Skladniki)
        {
            if (string.IsNullOrWhiteSpace(s.Nazwa))
            {
                return (false, "Nazwa składnika nie może być pusta.", null);
            }

            if (s.Ilosc <= 0)
            {
                return (false, $"Ilość składnika '{s.Nazwa}' musi być większa od 0.", null);
            }

            if (s.Cena < 0)
            {
                return (false, $"Cena składnika '{s.Nazwa}' nie może być ujemna.", null);
            }
        }

        if (dostawa.ID <= 0)
        {
            dostawa.ID = PobierzKolejneIdDostawy();
        }
        else if (dostawa.ID >= _kolejneIdDostawy)
        {
            _kolejneIdDostawy = dostawa.ID + 1;
        }

        foreach (var dostarczony in dostawa.Skladniki)
        {
            string czystaNazwa = dostarczony.Nazwa.Trim();
            var istniejacy = _magazyn.Skladniki.FirstOrDefault(s =>
                (dostarczony.ID > 0 && s.ID == dostarczony.ID) ||
                string.Equals(s.Nazwa, czystaNazwa, StringComparison.OrdinalIgnoreCase));

            if (istniejacy != null)
            {
                istniejacy.Ilosc += dostarczony.Ilosc;
                if (dostarczony.Cena >= 0)
                {
                    istniejacy.Cena = dostarczony.Cena;
                }
            }
            else
            {
                int noweId = dostarczony.ID > 0 && !_magazyn.Skladniki.Any(s => s.ID == dostarczony.ID)
                    ? dostarczony.ID
                    : PobierzKolejneIdSkladnika();

                dostarczony.ID = noweId;
                _magazyn.Skladniki.Add(new Skladnik(noweId, czystaNazwa, dostarczony.Ilosc, dostarczony.Cena));
            }
        }

        if (!_magazyn.Dostawy.Contains(dostawa))
        {
            _magazyn.Dostawy.Add(dostawa);
        }

        return (true, $"Przyjęto dostawę: {dostawa.wyswietlDostawe()}", dostawa);
    }

    public (bool Sukces, string Komunikat, Dostawa? Dostawa, decimal? StaraCena, string? NazwaIstniejacego) PrzyjmijDostawe(
        Uzytkownik? wykonujacy,
        string dostawca,
        string nazwaSkladnika,
        int ilosc,
        decimal cena)
    {
        if (wykonujacy is not Pracownik)
        {
            return (false, "Brak uprawnień. Wymagana rola: Pracownik lub Menager.", null, null, null);
        }

        if (string.IsNullOrWhiteSpace(dostawca) || string.IsNullOrWhiteSpace(nazwaSkladnika))
        {
            return (false, "Nazwa dostawcy oraz nazwa składnika nie mogą być puste.", null, null, null);
        }

        if (ilosc <= 0 || cena < 0)
        {
            return (false, "Ilość musi być większa od 0, a cena nieujemna.", null, null, null);
        }

        string czystyDostawca = dostawca.Trim();
        string czystaNazwa = nazwaSkladnika.Trim();

        var istniejacy = _magazyn.Skladniki.FirstOrDefault(s =>
            string.Equals(s.Nazwa, czystaNazwa, StringComparison.OrdinalIgnoreCase));

        decimal? staraCena = istniejacy?.Cena;
        string? nazwaIstniejacego = istniejacy?.Nazwa;
        int idSkl = istniejacy?.ID ?? PobierzKolejneIdSkladnika();

        var skladnik = new Skladnik(idSkl, czystaNazwa, ilosc, cena);
        var dostawa = new Dostawa(PobierzKolejneIdDostawy(), czystyDostawca, new List<Skladnik> { skladnik }, DateTime.Now);

        var wynik = NowaDostawa(dostawa);
        return (wynik.Sukces, wynik.Komunikat, wynik.Dostawa, staraCena, nazwaIstniejacego);
    }

    public bool OddanieSkladnikow(Zamowienie? zamowienie)
    {
        if (zamowienie?.Skladniki == null || !zamowienie.Skladniki.Any())
        {
            return false;
        }

        var zapotrzebowanie = new Dictionary<Skladnik, int>();

        foreach (var wymagany in zamowienie.Skladniki)
        {
            if (wymagany.Ilosc <= 0)
            {
                return false;
            }

            var wMagazynie = _magazyn.Skladniki.FirstOrDefault(s =>
                (wymagany.ID > 0 && s.ID == wymagany.ID) ||
                string.Equals(s.Nazwa, wymagany.Nazwa, StringComparison.OrdinalIgnoreCase));

            if (wMagazynie == null)
            {
                return false;
            }

            if (zapotrzebowanie.ContainsKey(wMagazynie))
            {
                zapotrzebowanie[wMagazynie] += wymagany.Ilosc;
            }
            else
            {
                zapotrzebowanie[wMagazynie] = wymagany.Ilosc;
            }
        }

        foreach (var para in zapotrzebowanie)
        {
            if (para.Key.Ilosc < para.Value)
            {
                return false;
            }
        }

        foreach (var para in zapotrzebowanie)
        {
            para.Key.Ilosc -= para.Value;
        }

        return true;
    }

    public List<Skladnik> WyszukajSkladniki(string nazwa)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
        {
            return new List<Skladnik>();
        }

        string szukana = nazwa.Trim();
        return _magazyn.Skladniki.Where(s => s.sprawdz(szukana)).ToList();
    }

    public Skladnik? PobierzSkladnikPoId(int id)
    {
        return _magazyn.Skladniki.FirstOrDefault(s => s.ID == id);
    }

    public Skladnik? PobierzSkladnikPoIdLubNazwie(int id, string nazwa)
    {
        return _magazyn.Skladniki.FirstOrDefault(s =>
            (id > 0 && s.ID == id) ||
            string.Equals(s.Nazwa, nazwa, StringComparison.OrdinalIgnoreCase));
    }

    public (bool Sukces, string Komunikat, List<Dostawa> Dostawy) PobierzHistorieDostaw(Uzytkownik? wykonujacy)
    {
        if (wykonujacy is not Pracownik && wykonujacy is not Admin)
        {
            return (false, "Brak uprawnień. Wymagana rola: Pracownik, Menager lub Admin.", new List<Dostawa>());
        }

        return (true, "Historia dostaw", _magazyn.Dostawy.ToList());
    }

    private int PobierzKolejneIdDostawy()
    {
        int maxIstniejace = _magazyn.Dostawy.Any() ? _magazyn.Dostawy.Max(d => d.ID) : 0;
        if (_kolejneIdDostawy <= maxIstniejace)
        {
            _kolejneIdDostawy = maxIstniejace + 1;
        }

        return _kolejneIdDostawy++;
    }

    private int PobierzKolejneIdSkladnika()
    {
        return _magazyn.Skladniki.Any() ? _magazyn.Skladniki.Max(s => s.ID) + 1 : 1;
    }
}
