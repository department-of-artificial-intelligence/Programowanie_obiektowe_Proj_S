using Wypozyczalnia.Logic.Interfaces;
using Wypozyczalnia.Utils;
using Wypozyczalnia.DTO.Rowery;

namespace Wypozyczalnia.UI.ConsoleApp.Views;

public class MainConsoleView {
    private readonly IRowerService _rowerService;
    private readonly IKlientService _klientService;
    private readonly IWypozyczenieService _wypozyczenieService;
    private readonly IStatystykiRowerowService _statystykiRowerowService;
    private readonly IStatystykiWypozyczenService _statystykiWypozyczenService;

    public MainConsoleView(IRowerService rowerService, IKlientService klientService,
            IWypozyczenieService wypozyczenieService, IStatystykiRowerowService statystykiRowerow,
            IStatystykiWypozyczenService statystykiWypozyczen) {
        _rowerService = rowerService;
        _klientService = klientService;
        _wypozyczenieService = wypozyczenieService;
        _statystykiRowerowService = statystykiRowerow;
        _statystykiWypozyczenService = statystykiWypozyczen;
    }

    public void Uruchom() {
        while (true) {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n1. Rowery  2. Wypożyczenia  3. Wypożycz  4. Zakończ  5. Statystyki  6. Dodaj Rower 0. Wyjście");
            Console.Write("Wybierz wybór: ");
            Console.ResetColor();
            string? wybor = Console.ReadLine();

            try {
                switch (wybor) {
                    case "1": _rowerService.PobierzWszystkie().Print(); break;
                    case "2": _wypozyczenieService.PobierzWszystkie().Print(); break;
                    case "3": Wypozycz(); break;
                    case "4": Zakoncz(); break;
                    case "5": Statystyki(); break;
                    case "6": DodajRower(); break;
                    case "0": return;
                    default: Console.WriteLine("NIEZNANA OPCJA."); break;
                }
            }
            catch (Exception e) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Błąd: {e.Message}");
                Console.ResetColor();
            }
        }
    }

    private void Wypozycz() {
        var klienci = _klientService.PobierzWszystkich();
        for (int i = 0; i < klienci.Count; i++) {
            Console.WriteLine($"[{i + 1}] {klienci[i].Imie}");
        }
        Console.Write("Numer klienta: ");
        var klient = klienci[int.Parse(Console.ReadLine()!) - 1];

        var rowery = _rowerService.PobierzWszystkie();
        for (int i = 0; i < rowery.Count; i++) {
            Console.WriteLine($"[{i + 1}] {rowery[i].Nazwa}, {rowery[i].CenaZaGodzine} zł/h ({rowery[i].Status})");
        }
        Console.Write("Numer roweru: ");
        var rower = rowery[int.Parse(Console.ReadLine()!) - 1];

        var wypozyczenie = _wypozyczenieService.Wypozycz(klient, rower, DateTime.Now, DateTime.Now.AddHours(2));
        Console.WriteLine("Wypożyczono: ");
        wypozyczenie.Print();
    }

    private void Zakoncz() {
        var aktywne = _wypozyczenieService.PobierzAktywne();
        if(aktywne.Count == 0) {
            Console.WriteLine("Brak aktywnych wypożyczeń."); return;
        }
        for(int i = 0; i < aktywne.Count; i++) {
            Console.WriteLine($"[{i + 1}] {aktywne[i]}");
        }
        Console.Write("Numer wypożyczenia: ");
        var wypozyczenie = aktywne[int.Parse(Console.ReadLine()!) - 1];

        _wypozyczenieService.Zakoncz(wypozyczenie);
        wypozyczenie.Platnosc.Print();
    }

    private void Statystyki() {
        var rowery = _rowerService.PobierzWszystkie();
        var wypozyczenia = _wypozyczenieService.PobierzWszystkie();

        Console.WriteLine($"Dostępne rowery: {_statystykiRowerowService.LiczbaDostepnych(rowery)}");
        Console.WriteLine($"Średnia cena/h: {_statystykiRowerowService.SredniaCenaZaGodzine(rowery):F2} zł");
        Console.WriteLine($"Najdroższy rower: {_statystykiRowerowService.NajdrozszyRower(rowery)?.Nazwa}");
        Console.WriteLine($"Przychód: {_statystykiWypozyczenService.LacznyPrzychod(wypozyczenia)} zł");

        Console.WriteLine("\n ---- Rodzaje rowerów ----");
        foreach (var z in _statystykiRowerowService.StatystykiTypow(rowery))
            Console.WriteLine(z);

        Console.WriteLine("\n--- Klienci ---");
        foreach (var z in _statystykiWypozyczenService.StatystykiKlientow(wypozyczenia))
            Console.WriteLine(z);
    }

    private void DodajRower() {
        var dto = new DodajRowerDto();
        Console.Write("Nazwa: ");
        dto.Nazwa = Console.ReadLine()!;
        if (string.IsNullOrWhiteSpace(dto.Nazwa))
            throw new ArgumentException("Została podana pusta nazwa!");
        dto.Nazwa = dto.Nazwa.Trim();
        Console.Write("Cena za godzinę: ");
        dto.CenaZaGodzine = decimal.Parse(Console.ReadLine()!);
        if (dto.CenaZaGodzine <= 0)
            throw new ArgumentException("Cena musi byc większa od zera!");
        Console.Write("Elektryczny? (t/n): ");
        dto.CzyElektryczny = Console.ReadLine() == "t";

        var wynik = _rowerService.DodajRower(dto);
        Console.WriteLine($"Dodano: {wynik}");
    }


}