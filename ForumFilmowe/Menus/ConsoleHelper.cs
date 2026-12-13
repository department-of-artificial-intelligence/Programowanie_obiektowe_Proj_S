using System.Text;

namespace ForumFilmowe.Menus
{
    internal static class ConsoleHelper
    {
        public static void Line(string message, ConsoleColor color)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.ForegroundColor = color;
            }

            Console.WriteLine(message);
            if (!Console.IsOutputRedirected)
            {
                Console.ResetColor();
            }
        }

        public static void Heading(string text)
        {
            Line($"\n  ── {text} ──", ConsoleColor.Cyan);
        }

        public static void Success(string text)
        {
            Line("  " + text, ConsoleColor.Green);
        }

        public static void Warn(string text)
        {
            Line("  " + text, ConsoleColor.Yellow);
        }

        public static string Ask(string label)
        {
            Console.Write($"  {label} > ");
            var input = Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
            if (input == "!")
            {
                throw new OperationCanceledException();
            }

            return input;
        }

        public static int Number(string label, int min = 1, int max = int.MaxValue, int? fallback = null)
        {
            while (true)
            {
                var text = Ask(label);
                if (text == "" && fallback.HasValue)
                {
                    return fallback.Value;
                }

                if (int.TryParse(text, out int number) && number >= min && number <= max)
                {
                    return number;
                }
                Warn("Wpisz poprawną liczbę lub ! aby anulować.");
            }
        }

        public static bool Confirm(string label)
        {
            return Ask(label + " [t/N]").Equals("t", StringComparison.OrdinalIgnoreCase);
        }

        public static string Password(string prompt)
        {
            Console.Write($"  {prompt} > ");
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? throw new EndOfStreamException();
            }

            var input = new StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return input.ToString();
                }

                if (key.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    throw new OperationCanceledException();
                }

                if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input.Length--;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    input.Append(key.KeyChar);
                }
            }
        }
    }
}
