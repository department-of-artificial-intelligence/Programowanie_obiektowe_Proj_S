#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cukiernia.Model;
using Cukiernia.Services;

namespace Cukiernia.ConsoleApp;

public class Program
{
    private static readonly AuthService _authService = new AuthService();
    private static readonly KadryService _kadryService = new KadryService();
    private static readonly MagazynService _magazynService = new MagazynService();
    private static readonly ZamowienieService _zamowienieService = new ZamowienieService(_magazynService);

    private static Uzytkownik? _zalogowany = null;

    public static void Main(string[] args)
    {
        _kadryService.InicjalizujDaneStartowe();
        _magazynService.InicjalizujDaneStartowe();

        Console.WriteLine("=== SYSTEM CUKIERNIA (TUI) ===");
        Console.WriteLine("Wpisz HELP, aby zobaczyć listę komend i konta testowe. Wpisz EXIT, aby zakończyć.");

        while (true)
        {
            string etykietaSesji = _zalogowany != null
                ? $"{_zalogowany.Login} ({_zalogowany.GetType().Name})"
                : "Gość";

            Console.Write($"\n[{etykietaSesji}]> ");
            string? wejscie = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(wejscie)) continue;

            if (!PodzielArgumenty(wejscie, out string[] czesci))
            {
                Console.WriteLine("Błąd składni: niedomknięty cudzysłów.");
                continue;
            }

            if (czesci.Length == 0) continue;
            string komenda = czesci[0].ToUpperInvariant();

            if (komenda == "EXIT") break;

            try
            {
                switch (komenda)
                {
                    case "HELP":
                        WyswietlPomoc();
                        break;
                    case "LOGIN":
                        ObsluzLogin(czesci);
                        break;
                    case "LOGOUT":
                        ObsluzLogout();
                        break;
                    case "PASSWD":
                        ObsluzPasswd(czesci);
                        break;
                    case "CREATE_USER":
                        ObsluzCreateUser(czesci);
                        break;
                    case "DELETE_USER":
                        ObsluzDeleteUser(czesci);
                        break;
                    case "CREATE_DELIVERY":
                        ObsluzCreateDelivery(czesci);
                        break;
                    case "FIND_STOCK":
                        ObsluzFindStock(czesci);
                        break;
                    case "ORDER_TEMPLATE":
                        ObsluzOrderTemplate(czesci);
                        break;
                    case "ORDER_CUSTOM":
                        ObsluzOrderCustom();
                        break;
                    case "CANCEL_ORDER":
                        ObsluzCancelOrder(czesci);
                        break;
                    case "HIRE":
                        ObsluzHire(czesci);
                        break;
                    case "BONUS":
                        ObsluzBonus(czesci);
                        break;
                    case "FIRE":
                        ObsluzFire(czesci);
                        break;
                    case "PREPARE":
                        ObsluzPrepare(czesci);
                        break;
                    case "SHIP":
                        ObsluzShip(czesci);
                        break;
                    case "LIST":
                        ObsluzList(czesci);
                        break;
                    default:
                        Console.WriteLine("Nieznana komenda. Wpisz HELP.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd wykonania komendy: {ex.Message}");
            }
        }
    }

    private static bool PodzielArgumenty(string wejscie, out string[] wynik)
    {
        var lista = new List<string>();
        var bufor = new List<char>();
        bool wCudzyslowie = false;
        bool budujeToken = false;

        foreach (char c in wejscie)
        {
            if (c == '"')
            {
                wCudzyslowie = !wCudzyslowie;
                budujeToken = true;
            }
            else if (char.IsWhiteSpace(c) && !wCudzyslowie)
            {
                if (budujeToken)
                {
                    lista.Add(new string(bufor.ToArray()));
                    bufor.Clear();
                    budujeToken = false;
                }
            }
            else
            {
                bufor.Add(c);
                budujeToken = true;
            }
        }

        if (wCudzyslowie)
        {
            wynik = Array.Empty<string>();
            return false;
        }

        if (budujeToken)
        {
            lista.Add(new string(bufor.ToArray()));
        }

        wynik = lista.ToArray();
        return true;
    }

    private static void WypiszListe(IEnumerable<IWyswietlalny> elementy, string naglowek, int? wyroznioneId = null)
    {
        Console.WriteLine($"\n--- {naglowek} ---");
        var lista = elementy.ToList();
        if (!lista.Any())
        {
            Console.WriteLine("(brak wpisów)");
            return;
        }

        foreach (var item in lista)
        {
            string znacznik = (wyroznioneId.HasValue && item is Uzytkownik u && u.ID == wyroznioneId.Value)
                ? " <--- NOWY"
                : "";
            Console.WriteLine(item.PobierzOpisWiersza() + znacznik);
        }
    }

    private static bool TryParseDecimal(string tekst, out decimal wynik)
    {
        return decimal.TryParse(tekst.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out wynik);
    }

    private static void ObsluzLogin(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Użycie: LOGIN <login> <haslo>");
            return;
        }

        var (sukces, komunikat, uzytkownik) = _authService.Zaloguj(args[1], args[2]);
        Console.WriteLine(komunikat);
        if (sukces)
        {
            _zalogowany = uzytkownik;
        }
    }

    private static void ObsluzLogout()
    {
        if (_zalogowany == null)
        {
            Console.WriteLine("Nikt nie jest zalogowany.");
            return;
        }

        Console.WriteLine($"Wylogowano użytkownika {_zalogowany.Login}.");
        _zalogowany = null;
    }

    private static void ObsluzPasswd(string[] args)
    {
        if (_zalogowany == null)
        {
            Console.WriteLine("Musisz być zalogowany, aby zmienić hasło.");
            return;
        }

        if (args.Length < 2)
        {
            Console.WriteLine("Użycie: PASSWD <noweHaslo>");
            return;
        }

        var (_, komunikat) = _authService.ZmienHaslo(_zalogowany, args[1]);
        Console.WriteLine(komunikat);
    }

    private static void ObsluzCreateUser(string[] args)
    {
        if (_zalogowany is not Admin)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Admin.");
            return;
        }

        if (args.Length < 3)
        {
            Console.WriteLine("Użycie: CREATE_USER <imie> <nazwisko> [id] [klient|admin|menager|pracownik] [Magazyn|Wypiek|HR]");
            return;
        }

        string imie = args[1];
        string nazwisko = args[2];
        int idx = 3;
        int? podaneId = null;

        if (args.Length > idx && int.TryParse(args[idx], out int parsedId))
        {
            podaneId = parsedId;
            idx++;
        }

        string rola = args.Length > idx ? args[idx].ToLowerInvariant() : "klient";
        idx++;

        Dzial dzial = Dzial.Wypiek;
        if (args.Length > idx && !Enum.TryParse(args[idx], true, out dzial))
        {
            Console.WriteLine("Nieznany dział. Dostępne: Magazyn, Wypiek, HR.");
            return;
        }

        var (sukces, komunikat, nowy, opiekun, przejeciOsieroceni) =
            _kadryService.UtworzUzytkownika(_zalogowany, imie, nazwisko, podaneId, rola, dzial);

        Console.WriteLine(komunikat);
        if (!sukces || nowy == null)
        {
            return;
        }

        if (nowy.GetType() == typeof(Pracownik))
        {
            if (opiekun != null)
            {
                Console.WriteLine($"Przypisano automatycznie do zespołu managera: {opiekun.Login} (dział: {opiekun.Dzial}).");
            }
            else
            {
                Console.WriteLine($"Uwaga: brak managera w dziale {dzial} — pracownik zostanie przypisany po dodaniu managera dla tego działu.");
            }
        }
        else if (nowy is Menager && przejeciOsieroceni > 0)
        {
            Console.WriteLine($"Automatycznie przypisano osieroconych pracowników z działu {dzial}: {przejeciOsieroceni}.");
        }

        var (_, _, uzytkownicy) = _kadryService.PobierzZarzadzanych(_zalogowany);
        WypiszListe(uzytkownicy, "Lista użytkowników w magazynie", nowy.ID);
    }

    private static void ObsluzDeleteUser(string[] args)
    {
        if (_zalogowany is not Admin)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Admin.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int id))
        {
            Console.WriteLine("Użycie: DELETE_USER <id>");
            return;
        }

        var (sukces, komunikat, _) = _kadryService.UsunUzytkownika(_zalogowany, id);
        Console.WriteLine(komunikat);

        if (sukces)
        {
            var (_, _, uzytkownicy) = _kadryService.PobierzZarzadzanych(_zalogowany);
            WypiszListe(uzytkownicy, "Zaktualizowana lista użytkowników");
        }
    }

    private static void ObsluzCreateDelivery(string[] args)
    {
        if (_zalogowany is not Pracownik)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Pracownik lub Menager.");
            return;
        }

        if (args.Length < 5 || !int.TryParse(args[3], out int ilosc) || ilosc <= 0 || !TryParseDecimal(args[4], out decimal cena) || cena < 0)
        {
            Console.WriteLine("Użycie: CREATE_DELIVERY <dostawca> <nazwaSkl> <ilosc> <cena> (nazwy ze spacjami wpisz w cudzysłowie)");
            return;
        }

        var (sukces, komunikat, _, staraCena, nazwaIstniejacego) =
            _magazynService.PrzyjmijDostawe(_zalogowany, args[1], args[2], ilosc, cena);

        Console.WriteLine(komunikat);
        if (!sukces)
        {
            return;
        }

        if (staraCena.HasValue && staraCena.Value != cena && !string.IsNullOrEmpty(nazwaIstniejacego))
        {
            Console.WriteLine($"Zaktualizowano cenę składnika '{nazwaIstniejacego}': {staraCena.Value:C} -> {cena:C}.");
        }

        WypiszListe(_magazynService.SprawdzZawartosc(), "Aktualny stan magazynu");
    }

    private static void ObsluzFindStock(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Użycie: FIND_STOCK <nazwaSkladnika>");
            return;
        }

        string szukana = args[1];
        var dostepne = _magazynService.WyszukajSkladniki(szukana);

        if (dostepne.Any())
        {
            WypiszListe(dostepne, $"Dostępne w magazynie dla '{szukana}'");
        }
        else
        {
            Console.WriteLine($"Składnik '{szukana}' jest niedostępny (brak w magazynie lub ilość wynosi 0).");
        }
    }

    private static void ObsluzOrderTemplate(string[] args)
    {
        if (_zalogowany is not Klient)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Klient.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int idSzablonu) || (idSzablonu != 1 && idSzablonu != 2))
        {
            Console.WriteLine("Użycie: ORDER_TEMPLATE <idSzablonu> (1 = Sernik, 2 = Szarlotka)");
            return;
        }

        var (sukces, komunikat, _) = _zamowienieService.ZlozZamowienieSzablon(_zalogowany, idSzablonu);
        Console.WriteLine(komunikat);

        if (sukces)
        {
            var (_, naglowek, zamowienia) = _zamowienieService.PobierzZamowienia(_zalogowany);
            WypiszListe(zamowienia, naglowek);
        }
    }

    private static void ObsluzOrderCustom()
    {
        if (_zalogowany is not Klient)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Klient.");
            return;
        }

        WypiszListe(_magazynService.SprawdzZawartosc(), "Dostępne składniki w magazynie");

        Console.Write("Podaj pary <idSkl>:<ilosc> oddzielone spacją (np. 1:2 2:1): ");
        string? linia = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(linia))
        {
            Console.WriteLine("Anulowano tworzenie zamówienia.");
            return;
        }

        var pozycje = new List<(int IdSkladnika, int Ilosc)>();
        foreach (var para in linia.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var elementy = para.Split(':');
            if (elementy.Length != 2 || !int.TryParse(elementy[0], out int idSkl) || !int.TryParse(elementy[1], out int ilosc) || ilosc <= 0)
            {
                Console.WriteLine($"Błędny format pary '{para}'. Przerwano.");
                return;
            }

            pozycje.Add((idSkl, ilosc));
        }

        var (sukces, komunikat, zam) = _zamowienieService.ZlozZamowienieCustomowe(_zalogowany, pozycje);
        if (!sukces || zam == null)
        {
            Console.WriteLine(komunikat);
            return;
        }

        Console.WriteLine($"\n{komunikat}");
        Console.WriteLine(zam.PobierzOpisWiersza());

        var (_, naglowek, zamowienia) = _zamowienieService.PobierzZamowienia(_zalogowany);
        WypiszListe(zamowienia, naglowek);
    }

    private static void ObsluzCancelOrder(string[] args)
    {
        if (_zalogowany is not Klient)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Klient.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int idZam))
        {
            Console.WriteLine("Użycie: CANCEL_ORDER <idZamowienia>");
            return;
        }

        var (_, komunikat, _) = _zamowienieService.AnulujZamowienie(_zalogowany, idZam);
        Console.WriteLine(komunikat);

        var (_, naglowek, zamowienia) = _zamowienieService.PobierzZamowienia(_zalogowany);
        WypiszListe(zamowienia, naglowek);
    }

    private static void ObsluzHire(string[] args)
    {
        if (_zalogowany is not Menager)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Menager.");
            return;
        }

        if (args.Length < 4 || !TryParseDecimal(args[3], out decimal wyplata) || wyplata <= 0)
        {
            Console.WriteLine("Użycie: HIRE <imie> <nazwisko> <wyplata>");
            return;
        }

        var (sukces, komunikat, nowy) = _kadryService.ZatrudnijPracownika(_zalogowany, args[1], args[2], wyplata);
        if (!sukces || nowy == null)
        {
            Console.WriteLine(komunikat);
            return;
        }

        bool wBazie = _kadryService.CzyWSystemie(nowy);
        Console.WriteLine($"{komunikat} Obecny w Magazyn.Uzytkownicy: {(wBazie ? "TAK" : "NIE")}.");

        var (_, naglowek, podwladni) = _kadryService.PobierzZarzadzanych(_zalogowany);
        WypiszListe(podwladni, naglowek, nowy.ID);
    }

    private static void ObsluzBonus(string[] args)
    {
        if (_zalogowany is not Menager)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Menager.");
            return;
        }

        if (args.Length < 3 || !int.TryParse(args[1], out int idPrac) || !TryParseDecimal(args[2], out decimal kwota) || kwota <= 0)
        {
            Console.WriteLine("Użycie: BONUS <idPracownika> <kwota>");
            return;
        }

        var (sukces, komunikat, _) = _kadryService.PrzyznajPremie(_zalogowany, idPrac, kwota);
        Console.WriteLine(komunikat);

        if (sukces)
        {
            var (_, naglowek, podwladni) = _kadryService.PobierzZarzadzanych(_zalogowany);
            WypiszListe(podwladni, naglowek);
        }
    }

    private static void ObsluzFire(string[] args)
    {
        if (_zalogowany is not Menager)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Menager.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int id))
        {
            Console.WriteLine("Użycie: FIRE <idPracownika>");
            return;
        }

        var (sukces, komunikat, _) = _kadryService.ZwolnijPracownika(_zalogowany, id);
        Console.WriteLine(komunikat);

        if (sukces)
        {
            var (_, naglowek, podwladni) = _kadryService.PobierzZarzadzanych(_zalogowany);
            WypiszListe(podwladni, naglowek);
        }
    }

    private static void ObsluzPrepare(string[] args)
    {
        if (_zalogowany is not Pracownik)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Pracownik lub Menager.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int idZam))
        {
            Console.WriteLine("Użycie: PREPARE <idZamowienia>");
            return;
        }

        var (sukces, komunikat, _) = _zamowienieService.PrzygotujZamowienie(_zalogowany, idZam);
        Console.WriteLine(komunikat);

        if (sukces)
        {
            WypiszListe(_magazynService.SprawdzZawartosc(), "Stan magazynu po pobraniu składników");
        }
    }

    private static void ObsluzShip(string[] args)
    {
        if (_zalogowany is not Pracownik)
        {
            Console.WriteLine("Brak uprawnień. Wymagana rola: Pracownik lub Menager.");
            return;
        }

        if (args.Length < 2 || !int.TryParse(args[1], out int idZam))
        {
            Console.WriteLine("Użycie: SHIP <idZamowienia>");
            return;
        }

        var (_, komunikat, _) = _zamowienieService.WyslijZamowienie(_zalogowany, idZam);
        Console.WriteLine(komunikat);

        var (ok, _, zamowienia) = _zamowienieService.PobierzZamowienia(_zalogowany);
        if (ok)
        {
            WypiszListe(zamowienia, "Lista wszystkich zamówień");
        }
    }

    private static void ObsluzList(string[] args)
    {
        string cel = args.Length >= 2 ? args[1].ToLowerInvariant() : "";
        switch (cel)
        {
            case "users":
                {
                    var (sukces, komunikat, uzytkownicy) = _kadryService.PobierzZarzadzanych(_zalogowany);
                    if (!sukces)
                    {
                        Console.WriteLine(komunikat);
                        return;
                    }
                    WypiszListe(uzytkownicy, komunikat);
                    break;
                }

            case "stock":
                WypiszListe(_magazynService.SprawdzZawartosc(), "Magazyn");
                break;

            case "orders":
                {
                    var (sukces, komunikat, zamowienia) = _zamowienieService.PobierzZamowienia(_zalogowany);
                    if (!sukces)
                    {
                        Console.WriteLine(komunikat);
                        return;
                    }
                    WypiszListe(zamowienia, komunikat);
                    break;
                }

            case "deliveries":
                {
                    var (sukces, komunikat, dostawy) = _magazynService.PobierzHistorieDostaw(_zalogowany);
                    if (!sukces)
                    {
                        Console.WriteLine(komunikat);
                        return;
                    }
                    WypiszListe(dostawy, komunikat);
                    break;
                }

            default:
                Console.WriteLine("Użycie: LIST <users|stock|orders|deliveries>");
                break;
        }
    }

    private static void WyswietlPomoc()
    {
        Console.WriteLine(@"
Konta startowe:
  Admin:     admin / admin123
  Menager:   marek.k / haslo1
  Klient:    jan.nowak / start123 (aktywny rabat 15%)
  Pracownik: piotr.piekarski / pracownik123

Komendy (nazwy ze spacjami wpisuj w cudzysłowie, np. ""Cukier puder""):
  LOGIN <login> <haslo>
  LOGOUT
  PASSWD <noweHaslo>                                                    (Zalogowani)
  LIST <users|stock|orders|deliveries>                                  (wg uprawnień)
  FIND_STOCK <nazwaSkladnika>
  CREATE_USER <imie> <nazwisko> [id] [klient|admin|menager|pracownik] [Magazyn|Wypiek|HR] (Admin)
  DELETE_USER <id>                                                      (Admin)
  CREATE_DELIVERY <dostawca> <nazwaSkl> <ilosc> <cena>                  (Pracownik/Menager)
  ORDER_TEMPLATE <1|2>                                                  (Klient)
  ORDER_CUSTOM                                                          (Klient)
  CANCEL_ORDER <idZamowienia>                                           (Klient)
  HIRE <imie> <nazwisko> <wyplata>                                      (Menager)
  BONUS <idPracownika> <kwota>                                          (Menager)
  FIRE <idPracownika>                                                   (Menager)
  PREPARE <idZamowienia>                                                (Pracownik/Menager)
  SHIP <idZamowienia>                                                   (Pracownik/Menager)
  EXIT");
    }
}
