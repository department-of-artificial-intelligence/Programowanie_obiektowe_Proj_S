#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Cukiernia.DAL;
using Cukiernia.Model;

namespace Cukiernia.Services;

public class KadryService
{
    private readonly Magazyn _magazyn;

    public KadryService() : this(Magazyn.Instance) { }

    public KadryService(Magazyn magazyn)
    {
        _magazyn = magazyn ?? throw new ArgumentNullException(nameof(magazyn));
    }

    public int PobierzKolejneIdUzytkownika()
    {
        return _magazyn.Uzytkownicy.Any()
            ? _magazyn.Uzytkownicy.Max(u => u.ID) + 1
            : 1;
    }

    public string WygenerujUnikalnyLogin(string imie, string nazwisko)
    {
        string baza = $"{imie.Trim().ToLowerInvariant()}.{nazwisko.Trim().ToLowerInvariant()}";
        string kandydat = baza;
        int licznik = 2;

        while (_magazyn.Uzytkownicy.Any(u => string.Equals(u.Login, kandydat, StringComparison.OrdinalIgnoreCase)))
        {
            kandydat = $"{baza}{licznik++}";
        }

        return kandydat;
    }

    public void InicjalizujDaneStartowe()
    {
        if (_magazyn.Uzytkownicy.Any())
        {
            return;
        }

        var admin = new Admin(1, "Adam", "Kowalski", "admin", "admin123", 8000m, 3);
        _magazyn.Uzytkownicy.Add(admin);

        var menager = new Menager(2, "Marek", "Kierownik", "marek.k", "haslo1", 5500m, Dzial.Wypiek);
        _magazyn.Uzytkownicy.Add(menager);

        var wynikKlienta = UtworzUzytkownika(admin, "Jan", "Nowak", 3, "klient", Dzial.Wypiek);
        if (wynikKlienta.Uzytkownik is Klient klient)
        {
            klient.Rabaty = true;
            klient.AdresDostawy = "ul. Fiołkowa 10, Częstochowa";
        }

        ZatrudnijPracownika(menager, "Piotr", "Piekarski", 4000m);
    }

    public (bool Sukces, string Komunikat, Uzytkownik? Uzytkownik, Menager? Opiekun, int LiczbaPrzejetychOsieroconych) UtworzUzytkownika(
        Uzytkownik? wykonujacy,
        string imie,
        string nazwisko,
        int? id = null,
        string rola = "klient",
        Dzial dzial = Dzial.Wypiek)
    {
        if (wykonujacy is not Admin)
        {
            return (false, "Brak uprawnień. Wymagana rola: Admin.", null, null, 0);
        }

        if (string.IsNullOrWhiteSpace(imie) || string.IsNullOrWhiteSpace(nazwisko))
        {
            return (false, "Imię i nazwisko nie mogą być puste.", null, null, 0);
        }

        string rolaNorm = string.IsNullOrWhiteSpace(rola) ? "klient" : rola.Trim().ToLowerInvariant();
        string[] dozwoloneRole = { "klient", "admin", "menager", "manager", "pracownik" };
        if (!dozwoloneRole.Contains(rolaNorm))
        {
            return (false, "Nieznana rola. Dostępne: klient, admin, menager, pracownik.", null, null, 0);
        }

        int doceloweId;
        if (id.HasValue)
        {
            if (id.Value <= 0)
            {
                return (false, "ID użytkownika musi być liczbą większą od 0.", null, null, 0);
            }

            if (_magazyn.Uzytkownicy.Any(u => u.ID == id.Value))
            {
                return (false, $"Użytkownik o ID {id.Value} już istnieje.", null, null, 0);
            }

            doceloweId = id.Value;
        }
        else
        {
            doceloweId = PobierzKolejneIdUzytkownika();
        }

        string czysteImie = imie.Trim();
        string czysteNazwisko = nazwisko.Trim();
        string defaultLogin = WygenerujUnikalnyLogin(czysteImie, czysteNazwisko);
        const string defaultHaslo = "start123";

        Uzytkownik nowy = rolaNorm switch
        {
            "admin" => new Admin(doceloweId, czysteImie, czysteNazwisko, defaultLogin, defaultHaslo, 6000m, 1),
            "menager" or "manager" => new Menager(doceloweId, czysteImie, czysteNazwisko, defaultLogin, defaultHaslo, 5500m, dzial),
            "pracownik" => new Pracownik(doceloweId, czysteImie, czysteNazwisko, defaultLogin, defaultHaslo, 4000m, dzial),
            _ => new Klient(doceloweId, czysteImie, czysteNazwisko, defaultLogin, defaultHaslo, false)
        };

        _magazyn.Uzytkownicy.Add(nowy);

        Menager? opiekun = null;
        int przejeciOsieroceni = 0;

        if (nowy.GetType() == typeof(Pracownik) && nowy is Pracownik nowyPracownik)
        {
            opiekun = _magazyn.Uzytkownicy
                .OfType<Menager>()
                .FirstOrDefault(m => m.Dzial == dzial);

            opiekun?.Pracownicy.Add(nowyPracownik);
        }
        else if (nowy is Menager nowyMenager)
        {
            przejeciOsieroceni = PrzypiszOsieroconychPracownikow(nowyMenager);
        }

        string komunikat = $"Utworzono konto: {nowy.Login} (ID: {nowy.ID}, hasło domyślne: {nowy.Haslo}).";
        return (true, komunikat, nowy, opiekun, przejeciOsieroceni);
    }

    public (bool Sukces, string Komunikat, Uzytkownik? Usuniety) UsunUzytkownika(Uzytkownik? wykonujacy, int idUzytkownika)
    {
        if (wykonujacy is not Admin)
        {
            return (false, "Brak uprawnień. Wymagana rola: Admin.", null);
        }

        if (idUzytkownika == wykonujacy.ID)
        {
            return (false, "Nie możesz usunąć własnego konta.", null);
        }

        var cel = _magazyn.Uzytkownicy.FirstOrDefault(u => u.ID == idUzytkownika);
        if (cel == null)
        {
            return (false, $"Nie znaleziono użytkownika o ID {idUzytkownika}.", null);
        }

        _magazyn.Uzytkownicy.Remove(cel);

        if (cel is Pracownik pracownikToRemove)
        {
            foreach (var manager in _magazyn.Uzytkownicy.OfType<Menager>())
            {
                manager.Pracownicy.Remove(pracownikToRemove);
            }
        }

        if (cel is Menager usunietyMenager)
        {
            var zastepca = _magazyn.Uzytkownicy
                .OfType<Menager>()
                .FirstOrDefault(m => m.Dzial == usunietyMenager.Dzial);

            if (zastepca != null)
            {
                PrzypiszOsieroconychPracownikow(zastepca);
            }
        }

        return (true, $"Usunięto z systemu: {cel.Imie} {cel.Nazwisko} (ID: {idUzytkownika}).", cel);
    }

    public (bool Sukces, string Komunikat, Pracownik? Pracownik) ZatrudnijPracownika(
        Uzytkownik? wykonujacy,
        string imie,
        string nazwisko,
        decimal wyplata)
    {
        if (wykonujacy is not Menager menager)
        {
            return (false, "Brak uprawnień. Wymagana rola: Menager.", null);
        }

        if (string.IsNullOrWhiteSpace(imie) || string.IsNullOrWhiteSpace(nazwisko))
        {
            return (false, "Imię i nazwisko nie mogą być puste.", null);
        }

        if (wyplata <= 0)
        {
            return (false, "Wypłata musi być większa od 0.", null);
        }

        string czysteImie = imie.Trim();
        string czysteNazwisko = nazwisko.Trim();
        int nextId = PobierzKolejneIdUzytkownika();
        string defaultLogin = WygenerujUnikalnyLogin(czysteImie, czysteNazwisko);
        const string defaultHaslo = "pracownik123";

        var nowy = new Pracownik(nextId, czysteImie, czysteNazwisko, defaultLogin, defaultHaslo, wyplata, menager.Dzial);
        menager.Pracownicy.Add(nowy);
        _magazyn.Uzytkownicy.Add(nowy);

        return (true, $"Zatrudniono pracownika {nowy.Login} (hasło: {nowy.Haslo}).", nowy);
    }

    public (bool Sukces, string Komunikat, Pracownik? Zwolniony) ZwolnijPracownika(Uzytkownik? wykonujacy, int idPracownika)
    {
        if (wykonujacy is not Menager menager)
        {
            return (false, "Brak uprawnień. Wymagana rola: Menager.", null);
        }

        if (idPracownika == menager.ID)
        {
            return (false, "Nie możesz usunąć własnego konta.", null);
        }

        var cel = menager.Pracownicy.FirstOrDefault(p => p.ID == idPracownika);
        if (cel == null)
        {
            return (false, $"Pracownik o ID {idPracownika} nie należy do Twojego zespołu.", null);
        }

        menager.Pracownicy.Remove(cel);
        _magazyn.Uzytkownicy.Remove(cel);

        foreach (var innyMenager in _magazyn.Uzytkownicy.OfType<Menager>())
        {
            innyMenager.Pracownicy.Remove(cel);
        }

        return (true, $"Usunięto z systemu: {cel.Imie} {cel.Nazwisko} (ID: {idPracownika}).", cel);
    }

    public (bool Sukces, string Komunikat, Pracownik? Pracownik) PrzyznajPremie(
        Uzytkownik? wykonujacy,
        int idPracownika,
        decimal kwota)
    {
        if (wykonujacy is not Menager menager)
        {
            return (false, "Brak uprawnień. Wymagana rola: Menager.", null);
        }

        if (kwota <= 0)
        {
            return (false, "Kwota premii musi być większa od 0.", null);
        }

        var pracownik = menager.Pracownicy.FirstOrDefault(p => p.ID == idPracownika);
        if (pracownik == null)
        {
            return (false, $"Pracownik o ID {idPracownika} nie należy do Twojego zespołu.", null);
        }

        pracownik.Wyplata += kwota;
        return (true, $"Przyznano premię {kwota:C} pracownikowi {pracownik.Imie} {pracownik.Nazwisko}.", pracownik);
    }

    public (bool Sukces, string Komunikat, List<Uzytkownik> Uzytkownicy) PobierzZarzadzanych(Uzytkownik? wykonujacy)
    {
        if (wykonujacy is Admin)
        {
            return (true, "Wszyscy użytkownicy", _magazyn.Uzytkownicy.ToList());
        }

        if (wykonujacy is Menager menager)
        {
            return (true, "Twoi podwładni", menager.Pracownicy.Cast<Uzytkownik>().ToList());
        }

        return (false, "Brak uprawnień. Wymagana rola: Admin lub Menager.", new List<Uzytkownik>());
    }

    public bool CzyWSystemie(Uzytkownik uzytkownik)
    {
        return _magazyn.Uzytkownicy.Contains(uzytkownik);
    }

    private int PrzypiszOsieroconychPracownikow(Menager docelowyMenager)
    {
        var juzPrzypisani = _magazyn.Uzytkownicy
            .OfType<Menager>()
            .Where(m => m != docelowyMenager)
            .SelectMany(m => m.Pracownicy)
            .ToHashSet();

        var osieroceni = _magazyn.Uzytkownicy
            .Where(u => u.GetType() == typeof(Pracownik))
            .Cast<Pracownik>()
            .Where(p => p.Dzial == docelowyMenager.Dzial &&
                        !juzPrzypisani.Contains(p) &&
                        !docelowyMenager.Pracownicy.Contains(p))
            .ToList();

        docelowyMenager.Pracownicy.AddRange(osieroceni);
        return osieroceni.Count;
    }
}
