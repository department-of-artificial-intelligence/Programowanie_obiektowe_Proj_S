using System.Globalization;
using System.Text;
using BikeRental.ConsoleApp;
using BikeRental.DAL;
using BikeRental.Services;
using Microsoft.Data.Sqlite;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");

if (args.Length != 0 && (args.Length != 2 || args[0] != "--database" || string.IsNullOrWhiteSpace(args[1])))
{
    Console.Error.WriteLine("Użycie: BikeRental.Console [--database ścieżka-do-pliku]");
    return 2;
}

try
{
    var factory = BikeRentalDatabase.Open(args.Length == 2 ? args[1] : null);
    var rentals = new BikeRentalManager(factory, new HourlyRentalPriceCalculator(), TimeProvider.System);
    new RentalMenu(rentals, new StatisticsService(rentals)).Run();
    return 0;
}
catch (Exception error) when (error is SqliteException or IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine($"Nie udało się otworzyć bazy danych. {error.Message}");
    return 1;
}
