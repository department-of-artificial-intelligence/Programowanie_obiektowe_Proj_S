using Wypozyczalnia.Utils.Abstractions;
namespace Wypozyczalnia.Utils;

public static class Extensions {
    public static void Print(this IPrintable obj) {
        Console.WriteLine(obj);
    }
    public static void Print(this IEnumerable<IPrintable> kolekcja) {
        foreach(var z in kolekcja) {
            z.Print();
        }
    }
}