using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.Utils;

public static class Extensions {
    public static void Print(this IPrintable obj) {
        Console.WriteLine(obj);
    }

    public static void Print(this IEnumerable<IPrintable> kolekcja) {
        bool cokolwiek = false;
        foreach (var z in kolekcja) {
            z.Print();
            cokolwiek = true;
        }
        if (!cokolwiek)
            Console.WriteLine("(brak danych)");
    }

    // formatowanie kwot w jednym miejscu
    public static string ToMoney(this decimal kwota, string waluta = "PLN") =>
        $"{kwota:N2} {waluta}";
}
