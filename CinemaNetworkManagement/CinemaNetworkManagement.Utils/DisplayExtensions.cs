namespace CinemaNetworkManagement.Utils;

public static class DisplayExtensions
{
    public static void Display<T>(this IEnumerable<T> items, Func<T, string> format)
    {
        foreach (T item in items)
            Console.WriteLine(format(item));
    }
}
