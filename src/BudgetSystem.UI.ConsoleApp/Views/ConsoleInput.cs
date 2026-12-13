using System.Globalization;

namespace BudgetSystem.UI.ConsoleApp.Views;

// wczytywanie i walidacja danych z konsoli + kolorowe komunikaty
public static class ConsoleInput {
    private static readonly string[] FormatyDat = ["dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd"];

    public static string ReadLine() =>
        Console.ReadLine() ?? throw new EndOfStreamException("Koniec danych wejściowych.");

    public static string ReadString(string prompt, bool allowEmpty = false) {
        while (true) {
            Console.Write(prompt);
            string tekst = ReadLine().Trim();
            if (allowEmpty || tekst.Length > 0)
                return tekst;
            Error("Wartość nie może być pusta.");
        }
    }

    public static int ReadInt(string prompt) {
        while (true) {
            Console.Write(prompt);
            if (int.TryParse(ReadLine().Trim(), out int liczba))
                return liczba;
            Error("Podaj liczbę całkowitą.");
        }
    }

    public static int ReadInt(string prompt, int defaultValue) {
        while (true) {
            Console.Write($"{prompt} [{defaultValue}]: ");
            string tekst = ReadLine().Trim();
            if (tekst.Length == 0)
                return defaultValue;
            if (int.TryParse(tekst, out int liczba))
                return liczba;
            Error("Podaj liczbę całkowitą.");
        }
    }

    public static decimal ReadDecimal(string prompt, bool mustBePositive = true) {
        while (true) {
            Console.Write(prompt);
            if (TryParseDecimal(ReadLine(), out decimal kwota) && (!mustBePositive || kwota > 0))
                return kwota;
            Error(mustBePositive ? "Podaj kwotę większą od 0 (np. 120,50)." : "Podaj poprawną kwotę (np. 120,50).");
        }
    }

    public static decimal? ReadOptionalDecimal(string prompt) {
        while (true) {
            Console.Write(prompt);
            string tekst = ReadLine().Trim();
            if (tekst.Length == 0)
                return null;
            if (TryParseDecimal(tekst, out decimal kwota) && kwota > 0)
                return kwota;
            Error("Podaj kwotę większą od 0 lub zostaw puste.");
        }
    }

    public static DateTime ReadDate(string prompt, DateTime defaultValue) =>
        ReadOptionalDate($"{prompt} [{defaultValue:dd.MM.yyyy}]: ") ?? defaultValue;

    public static DateTime? ReadOptionalDate(string prompt) {
        while (true) {
            Console.Write(prompt);
            string tekst = ReadLine().Trim();
            if (tekst.Length == 0)
                return null;
            if (DateTime.TryParseExact(tekst, FormatyDat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
                return data;
            Error("Podaj datę w formacie dd.MM.rrrr.");
        }
    }

    // miesiąc w formacie MM.rrrr, domyślnie bieżący
    public static (int Year, int Month) ReadMonth(string prompt = "Miesiąc") {
        var dzis = DateTime.Today;
        while (true) {
            Console.Write($"{prompt} (MM.rrrr) [{dzis:MM.yyyy}]: ");
            string tekst = ReadLine().Trim();
            if (tekst.Length == 0)
                return (dzis.Year, dzis.Month);
            if (DateTime.TryParseExact(tekst, ["MM.yyyy", "M.yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
                return (data.Year, data.Month);
            Error("Podaj miesiąc w formacie MM.rrrr (np. 03.2026).");
        }
    }

    public static bool ReadYesNo(string prompt) {
        Console.Write($"{prompt} (t/n): ");
        return ReadLine().Trim().ToLower() is "t" or "tak" or "y";
    }

    private static bool TryParseDecimal(string tekst, out decimal wynik) =>
        decimal.TryParse(tekst.Trim().Replace(" ", "").Replace(',', '.'),
            NumberStyles.Number, CultureInfo.InvariantCulture, out wynik);

    public static void Header(string tekst) {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n===== {tekst} =====");
        Console.ResetColor();
    }

    public static void Success(string tekst) => WriteColor(tekst, ConsoleColor.Green);
    public static void Warning(string tekst) => WriteColor(tekst, ConsoleColor.Yellow);
    public static void Error(string tekst) => WriteColor(tekst, ConsoleColor.Red);

    public static void WriteColor(string tekst, ConsoleColor kolor) {
        Console.ForegroundColor = kolor;
        Console.WriteLine(tekst);
        Console.ResetColor();
    }
}
