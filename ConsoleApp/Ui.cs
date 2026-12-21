using System.Globalization;

namespace ConsoleApp;

// Everything that prints on the screen or reads a line from the keyboard.
public static class Ui
{
    public static void Write(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    public static void Line(string text, ConsoleColor color = ConsoleColor.Gray) => Write(text + Environment.NewLine, color);

    public static void Ok(string text) => Line(text, ConsoleColor.Green);

    public static void Fail(string label, string message) => Line($"{label}  {message}", ConsoleColor.Red);

    public static void Banner()
    {
        Line($"Parking System v{AppInfo.Version}", ConsoleColor.Cyan);
        Line("(HELP for help)", ConsoleColor.DarkGray);
    }

    public static void Clear()
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();

        Banner();
    }

    public static void Help()
    {
        Line("SHOW   {customers|reservations|lots|slots|payments} [GROUP field]");
        Line("GET    {customer|lot|slot|reservation|payment} BY ID [id] [GROUP field]");
        Line("GET    {reservation|payment} BY USER [id] [GROUP field]");
        Line("GET    slot BY LOT [id] [GROUP field]");
        Line("ADD    {customer|reservation|lot|slot|payment}");
        Line("UPDATE {customer|reservation|lot|slot} [id]    (Enter keeps the [old] value)");
        Line("DELETE {customer|reservation|lot|slot} [id]");
        Line("CLEAR  clear the screen");
        Line("HELP   this help");
        Line("EXIT   quit");
        Line("GROUP field (USER = the customer):", ConsoleColor.DarkGray);
        Line("  customers     ID FIRSTNAME LASTNAME EMAIL NAME", ConsoleColor.DarkGray);
        Line("  lots          ID NAME ADDRESS", ConsoleColor.DarkGray);
        Line("  slots         ID LOT NUMBER FLAGS", ConsoleColor.DarkGray);
        Line("  reservations  ID SLOT USER START END DAY", ConsoleColor.DarkGray);
        Line("  payments      ID USER AMOUNT PAIDAT DAY", ConsoleColor.DarkGray);
    }

    public static void Table(string[] headers, IEnumerable<string[]> rows)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        foreach (string header in headers)
        {
            Console.Write($"{header}\t");
        }
        Console.WriteLine();
        Console.ResetColor();

        foreach (string[] row in rows)
        {
            foreach (string cell in row)
            {
                Console.Write($"{cell}\t");
            }
            Console.WriteLine();
        }
    }

    // Prints the items as one table. When group is the name of a field: one table per different value of that field.
    // fields = the names GROUP understands, each with a function that reads that field from an item.
    public static void Print<T>(IEnumerable<T> items, string[] headers, Func<T, string[]> row, string? group,
        params (string Name, Func<T, IComparable> Key)[] fields)
    {
        if (group is null)
        {
            Table(headers, items.Select(row));
            return;
        }

        var field = fields.FirstOrDefault(f => f.Name == group);
        if (field.Key is null)
        {
            Fail("INVALID GROUP", "choose one of: " + string.Join(" ", fields.Select(f => f.Name)));
            return;
        }

        foreach (var oneGroup in items.GroupBy(field.Key).OrderBy(g => g.Key))
        {
            Line($"{oneGroup.Key}  ({oneGroup.Count()})", ConsoleColor.Yellow);
            Table(headers, oneGroup.Select(row));
        }
    }

    // Prints "- Label [old value]: " and returns the answer as a T (text, number, date or enum).
    // Asks again until the answer can be converted. Enter keeps the old value.
    // Throws EndOfStreamException when the input is closed.
    public static T Ask<T>(string label, object? old = null)
    {
        while (true)
        {
            var shown = old is DateTime date ? date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) : old?.ToString();
            Write(string.IsNullOrEmpty(shown) ? $"- {label}: " : $"- {label} [{shown}]: ");

            var answer = Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
            if (answer == "" && old is not null)
                return (T)old;

            try
            {
                if (typeof(T).IsEnum)
                    return (T)Enum.Parse(typeof(T), answer, ignoreCase: true);

                if (typeof(T) == typeof(decimal))
                    answer = answer.Replace(',', '.'); // "15,5" would otherwise be read as 155

                return (T)Convert.ChangeType(answer, typeof(T), CultureInfo.InvariantCulture);
            }
            catch (Exception e) when (e is FormatException or ArgumentException or OverflowException or InvalidCastException)
            {
                Fail("INVALID VALUE", "try again");
            }
        }
    }
}
