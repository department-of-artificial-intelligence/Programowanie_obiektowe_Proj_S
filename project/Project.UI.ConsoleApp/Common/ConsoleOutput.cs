namespace Project.UI.ConsoleApp.Common;

internal static class ConsoleOutput
{
    public static void Header(string title)
    {
        Console.Clear();
        string line = new('=', Math.Max(title.Length + 4, 40));
        Console.WriteLine(line);
        Console.WriteLine($"  {title}");
        Console.WriteLine(line);
        Console.WriteLine();
    }

    public static void Success(string message) => WriteColored(message, ConsoleColor.Green);

    public static void Error(string message) => WriteColored(message, ConsoleColor.Red);

    public static void Info(string message) => WriteColored(message, ConsoleColor.Yellow);

    // Prints one indented line per item, or the "empty" message when there are none.
    public static void PrintList<T>(
        IReadOnlyCollection<T> items,
        string emptyMessage,
        Func<T, string> format)
    {
        if (items.Count == 0)
        {
            Info(emptyMessage);
            return;
        }

        Console.WriteLine();
        foreach (T item in items)
            Console.WriteLine($"  {format(item)}");
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");

        if (Console.IsInputRedirected)
            Console.ReadLine();
        else
            Console.ReadKey(intercept: true);

        Console.WriteLine();
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
