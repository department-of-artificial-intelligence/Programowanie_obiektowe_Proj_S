using System.Globalization;
using System.Text;

namespace Project.UI.ConsoleApp.Common;

internal static class ConsoleInput
{
    public static int ReadChoice(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;

            ConsoleOutput.Error($"Please enter a number from {min} to {max}.");
        }
    }

    // When "current" is given, pressing Enter keeps it.
    public static string ReadText(string prompt, string? current = null)
    {
        while (true)
        {
            Console.Write(current == null ? $"{prompt}: " : $"{prompt} [{current}]: ");
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(input))
                return input;

            if (current != null)
                return current;

            ConsoleOutput.Error("This value is required.");
        }
    }

    // When "current" is given, pressing Enter keeps it.
    public static decimal ReadPositiveDecimal(string prompt, decimal? current = null)
    {
        while (true)
        {
            Console.Write(current == null
                ? $"{prompt}: "
                : $"{prompt} [{current.Value.ToString(CultureInfo.CurrentCulture)}]: ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) && current != null)
                return current.Value;

            if (TryParseDecimal(input, out decimal value) && value > 0)
                return value;

            ConsoleOutput.Error("Please enter a number greater than 0.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        Console.Write($"{prompt}: ");

        if (Console.IsInputRedirected)
            return Console.ReadLine() ?? string.Empty;

        var password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length == 0)
                    continue;

                password.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }

    public static bool Confirm(string question)
    {
        while (true)
        {
            Console.Write($"{question} (y/n): ");

            switch (Console.ReadLine()?.Trim().ToLowerInvariant())
            {
                case "y" or "yes": return true;
                case "n" or "no": return false;
            }
        }
    }

    // Shows a numbered list and returns the chosen item, or null when the list
    // is empty or the user cancels.
    public static T? Pick<T>(
        string title,
        IReadOnlyList<T> items,
        Func<T, string> label,
        string emptyMessage) where T : class
    {
        if (items.Count == 0)
        {
            ConsoleOutput.Info(emptyMessage);
            return null;
        }

        Console.WriteLine();
        Console.WriteLine(title);

        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"  {i + 1}. {label(items[i])}");

        Console.WriteLine("  0. Cancel");

        int choice = ReadChoice("Select: ", 0, items.Count);
        return choice == 0 ? null : items[choice - 1];
    }

    private static bool TryParseDecimal(string? input, out decimal value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(input))
            return false;

        return decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
