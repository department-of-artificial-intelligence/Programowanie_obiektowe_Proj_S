namespace Gemini.UI
{
    public static class ConsoleHelper
    {
        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;

                Console.WriteLine("Wartość nie może być pusta.");
            }
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;

                Console.WriteLine("Podaj poprawną liczbę całkowitą.");
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0)
                    return result;

                Console.WriteLine("Podaj poprawną kwotę (np. 19,99).");
            }
        }

        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime result))
                    return result;

                Console.WriteLine("Podaj poprawną datę w formacie rrrr-mm-dd.");
            }
        }

        public static bool ReadYesNo(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim().Equals("t", StringComparison.OrdinalIgnoreCase) == true;
        }
    }
}