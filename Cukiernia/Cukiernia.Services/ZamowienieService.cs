#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Cukiernia.DAL;
using Cukiernia.Model;

namespace Cukiernia.Services;

public class ZamowienieService
{
    private const decimal RabatStalegoKlienta = 0.15m;

    private readonly Magazyn _magazyn;
    private readonly MagazynService _magazynService;
    private int _kolejneIdZamowienia = 1;

    public ZamowienieService() : this(Magazyn.Instance, new MagazynService(Magazyn.Instance)) { }

    public ZamowienieService(MagazynService magazynService)
        : this(Magazyn.Instance, magazynService) { }

    public ZamowienieService(Magazyn magazyn, MagazynService magazynService)
    {
        _magazyn = magazyn ?? throw new ArgumentNullException(nameof(magazyn));
        _magazynService = magazynService ?? throw new ArgumentNullException(nameof(magazynService));
    }

    public (bool Sukces, string Komunikat, Zamowienie? Zamowienie) ZlozZamowienieSzablon(
        Uzytkownik? wykonujacy,
        int idSzablonu)
    {
        if (wykonujacy is not Klient klient)
        {
            return (false, "Brak uprawnień. Wymagana rola: Klient.", null);
        }

        List<Skladnik> skladnikiSzablonu;
        if (idSzablonu == 1) // Sernik
        {
            skladnikiSzablonu = new List<Skladnik>
            {
                UtworzSkladnikZAktualnaCena(1, "Ser", 1, 15.00m),
                UtworzSkladnikZAktualnaCena(2, "Cukier", 1, 5.00m)
            };
        }
        else if (idSzablonu == 2) // Szarlotka
        {
            skladnikiSzablonu = new List<Skladnik>
            {
                UtworzSkladnikZAktualnaCena(3, "Jabłka", 5, 2.00m),
                UtworzSkladnikZAktualnaCena(4, "Mąka", 1, 3.00m)
            };
        }
        else
        {
            return (false, "Nieznany szablon zamówienia. Dostępne: 1 (Sernik), 2 (Szarlotka).", null);
        }

        var zamowienie = ZapiszNoweZamowienie(klient, skladnikiSzablonu);
        return (true, $"Złożono zamówienie #{zamowienie.IDZamowienia}. Cena bazowa: {zamowienie.CenaBazowa:C}, Cena końcowa: {zamowienie.CenaKoncowa:C}.", zamowienie);
    }

    public (bool Sukces, string Komunikat, Zamowienie? Zamowienie) ZlozZamowienieCustomowe(
        Uzytkownik? wykonujacy,
        IEnumerable<(int IdSkladnika, int Ilosc)>? pozycje)
    {
        if (wykonujacy is not Klient klient)
        {
            return (false, "Brak uprawnień. Wymagana rola: Klient.", null);
        }

        var listaPozycji = pozycje?.ToList();
        if (listaPozycji == null || !listaPozycji.Any())
        {
            return (false, "Zamówienie musi zawierać co najmniej jeden składnik.", null);
        }

        var scalone = new List<Skladnik>();
        foreach (var (idSkl, ilosc) in listaPozycji)
        {
            if (ilosc <= 0)
            {
                return (false, $"Ilość dla składnika o ID {idSkl} musi być większa od 0.", null);
            }

            var wzorzec = _magazynService.PobierzSkladnikPoId(idSkl);
            if (wzorzec == null)
            {
                return (false, $"Nie znaleziono składnika o ID {idSkl}.", null);
            }

            var juzDodany = scalone.FirstOrDefault(s => s.ID == wzorzec.ID);
            if (juzDodany != null)
            {
                juzDodany.Ilosc += ilosc;
            }
            else
            {
                scalone.Add(new Skladnik(wzorzec.ID, wzorzec.Nazwa, ilosc, wzorzec.Cena));
            }
        }

        var zamowienie = ZapiszNoweZamowienie(klient, scalone);
        return (true, $"Złożono zamówienie customowe #{zamowienie.IDZamowienia}.", zamowienie);
    }

    public (bool Sukces, string Komunikat, Zamowienie? Zamowienie) AnulujZamowienie(
        Uzytkownik? wykonujacy,
        int idZamowienia)
    {
        if (wykonujacy is not Klient klient)
        {
            return (false, "Brak uprawnień. Wymagana rola: Klient.", null);
        }

        var zamowienie = _magazyn.Zamowienia.FirstOrDefault(z => z.IDZamowienia == idZamowienia);
        if (zamowienie == null)
        {
            return (false, $"Nie znaleziono zamówienia o ID {idZamowienia}.", null);
        }

        if (zamowienie.KlientID != klient.ID)
        {
            return (false, $"Zamówienie #{idZamowienia} nie należy do Twojego konta.", zamowienie);
        }

        if (zamowienie.Status != "Nowe")
        {
            return (false, $"Nie można anulować zamówienia #{idZamowienia} — aktualny status: '{zamowienie.Status}' (wymagany: 'Nowe').", zamowienie);
        }

        zamowienie.zmienStatus("Anulowane");
        return (true, $"Zamówienie #{idZamowienia} zostało anulowane.", zamowienie);
    }

    public (bool Sukces, string Komunikat, Zamowienie? Zamowienie) PrzygotujZamowienie(
        Uzytkownik? wykonujacy,
        int idZamowienia)
    {
        if (wykonujacy is not Pracownik)
        {
            return (false, "Brak uprawnień. Wymagana rola: Pracownik lub Menager.", null);
        }

        var zamowienie = _magazyn.Zamowienia.FirstOrDefault(z => z.IDZamowienia == idZamowienia);
        if (zamowienie == null)
        {
            return (false, $"Nie znaleziono zamówienia o ID {idZamowienia}.", null);
        }

        if (zamowienie.Status != "Nowe")
        {
            return (false, $"Nie można przygotować zamówienia #{idZamowienia} — aktualny status: '{zamowienie.Status}' (wymagany: 'Nowe').", zamowienie);
        }

        if (!_magazynService.OddanieSkladnikow(zamowienie))
        {
            return (false, $"Brak wystarczających składników w magazynie dla zamówienia #{idZamowienia}. Status pozostał: '{zamowienie.Status}'.", zamowienie);
        }

        zamowienie.zmienStatus("W przygotowaniu");
        return (true, $"Zamówienie #{idZamowienia} zmieniło status na: {zamowienie.Status}.", zamowienie);
    }

    public (bool Sukces, string Komunikat, Zamowienie? Zamowienie) WyslijZamowienie(
        Uzytkownik? wykonujacy,
        int idZamowienia)
    {
        if (wykonujacy is not Pracownik)
        {
            return (false, "Brak uprawnień. Wymagana rola: Pracownik lub Menager.", null);
        }

        var zamowienie = _magazyn.Zamowienia.FirstOrDefault(z => z.IDZamowienia == idZamowienia);
        if (zamowienie == null)
        {
            return (false, $"Nie znaleziono zamówienia o ID {idZamowienia}.", null);
        }

        if (zamowienie.Status != "W przygotowaniu" && zamowienie.Status != "Gotowe")
        {
            return (false, $"Nie można wysłać zamówienia #{idZamowienia} — aktualny status: '{zamowienie.Status}' (wymagany: 'W przygotowaniu' lub 'Gotowe').", zamowienie);
        }

        zamowienie.zmienStatus("Wysłane");
        return (true, $"Zamówienie #{idZamowienia} zmieniło status na: {zamowienie.Status}.", zamowienie);
    }

    public (bool Sukces, string Komunikat, List<Zamowienie> Zamowienia) PobierzZamowienia(Uzytkownik? wykonujacy)
    {
        if (wykonujacy == null)
        {
            return (false, "Brak uprawnień. Zaloguj się, aby zobaczyć zamówienia.", new List<Zamowienie>());
        }

        if (wykonujacy is Klient klient)
        {
            var zamowieniaKlienta = _magazyn.Zamowienia
                .Where(z => z.KlientID == klient.ID)
                .ToList();
            return (true, "Twoje zamówienia", zamowieniaKlienta);
        }

        return (true, "Wszystkie zamówienia", _magazyn.Zamowienia.ToList());
    }

    private Skladnik UtworzSkladnikZAktualnaCena(int domyslneId, string domyslnaNazwa, int ilosc, decimal domyslnaCena)
    {
        var wMagazynie = _magazynService.PobierzSkladnikPoIdLubNazwie(domyslneId, domyslnaNazwa);
        return wMagazynie != null
            ? new Skladnik(wMagazynie.ID, wMagazynie.Nazwa, ilosc, wMagazynie.Cena)
            : new Skladnik(domyslneId, domyslnaNazwa, ilosc, domyslnaCena);
    }

    private Zamowienie ZapiszNoweZamowienie(Klient klient, List<Skladnik> skladniki)
    {
        var zamowienie = new Zamowienie(skladniki)
        {
            IDZamowienia = PobierzKolejneIdZamowienia(),
            KlientID = klient.ID,
            Status = "Nowe"
        };

        zamowienie.obliczCene();

        if (klient.Rabaty)
        {
            zamowienie.cenaPoZnizce(RabatStalegoKlienta);
        }

        _magazyn.Zamowienia.Add(zamowienie);
        return zamowienie;
    }

    private int PobierzKolejneIdZamowienia()
    {
        int maxIstniejace = _magazyn.Zamowienia.Any() ? _magazyn.Zamowienia.Max(z => z.IDZamowienia) : 0;
        if (_kolejneIdZamowienia <= maxIstniejace)
        {
            _kolejneIdZamowienia = maxIstniejace + 1;
        }

        return _kolejneIdZamowienia++;
    }
}
