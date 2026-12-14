using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Globalization;
using BikeRental.DTO;
using BikeRental.Extensions;
using BikeRental.Models;
using BikeRental.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.ConsoleApp;

internal sealed class RentalMenu(BikeRentalManager rentals, StatisticsService statistics)
{
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("""

                === System do zarządzania siecią wypożyczalni rowerów ===
                1. Punkty i dostępne rowery
                2. Lista klientów
                3. Dodaj klienta
                4. Dodaj rower
                5. Wypożycz rower
                6. Przyjmij zwrot
                7. Historia wypożyczeń
                8. Podsumowanie
                9. Statystyki według typu, punktu i klienta
                10. Dodaj punkt
                0. Zakończ
                """);
            Console.Write("Wybierz opcję: ");

            try
            {
                switch (ReadLine())
                {
                    case "0": return;
                    case "1": ShowInventory(); break;
                    case "2": ShowCustomers(); break;
                    case "3": AddCustomer(); break;
                    case "4": AddBike(); break;
                    case "5": RentBike(); break;
                    case "6": ReturnBike(); break;
                    case "7": ShowRentals(rentals.GetRentals()); break;
                    case "8": ShowOverview(); break;
                    case "9": ShowGroupedStatistics(); break;
                    case "10": AddStation(); break;
                    default: Console.WriteLine("Nieznana opcja."); break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (DbUpdateConcurrencyException)
            {
                Console.WriteLine("Dane zmieniły się w trakcie operacji. Sprawdź aktualny stan i spróbuj ponownie.");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("Nie udało się zapisać zmiany. Sprawdź aktualny stan i spróbuj ponownie.");
            }
            catch (SqliteException error)
            {
                Console.WriteLine($"Błąd bazy danych. {error.Message}");
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException or OverflowException)
            {
                Console.WriteLine(error is OverflowException ? "Podana wartość jest zbyt duża." : error.Message);
            }
        }
    }

    private bool ShowInventory()
    {
        bool hasBikes = false;
        foreach (var inventory in rentals.GetInventory())
        {
            Console.WriteLine($"{inventory.Station.Id}. {inventory.Station.Name}");
            if (inventory.Bikes.Count == 0)
                Console.WriteLine("  Brak dostępnych rowerów.");

            foreach (var bike in inventory.Bikes)
            {
                Console.WriteLine($"  #{bike.Id} {bike.Model} ({bike.Type.ToDisplayName()}) — {bike.HourlyRate:F2} zł/h");
                hasBikes = true;
            }
        }

        return hasBikes;
    }

    private void ShowStations()
    {
        foreach (var station in rentals.GetStations())
            Console.WriteLine($"{station.Id}. {station.Name}");
    }

    private void ShowCustomers()
    {
        foreach (var customer in rentals.GetCustomers())
            Console.WriteLine($"{customer.Id}. {customer.Name} ({customer.Email})");
    }

    private void AddStation()
    {
        int id = rentals.AddStation(Prompt("Nazwa punktu: "));
        Console.WriteLine($"Dodano punkt #{id}.");
    }

    private void AddCustomer()
    {
        string name = Prompt("Imię i nazwisko: ");
        string email = Prompt("E-mail: ");
        int id = rentals.AddCustomer(name, email);
        Console.WriteLine($"Dodano klienta #{id}.");
    }

    private void AddBike()
    {
        string model = Prompt("Model roweru: ");
        string input = Prompt("Stawka bazowa (zł/h): ").Replace(',', '.');
        if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal rate))
            throw new ArgumentException("Podaj poprawną stawkę.");

        Console.WriteLine("1. Miejski  2. Górski (+2 zł/h)  3. Elektryczny (+4 zł/h)");
        int type = ReadId("Typ roweru: ");
        if (!Enum.IsDefined((BikeType)type))
            throw new ArgumentException("Wybierz typ roweru od 1 do 3.");

        ShowStations();
        int stationId = ReadId("ID punktu: ");
        int id = rentals.AddBike(model, rate, (BikeType)type, stationId);
        Console.WriteLine($"Dodano rower #{id}.");
    }

    private void RentBike()
    {
        if (!ShowInventory())
            return;

        int bikeId = ReadId("ID roweru: ");
        ShowCustomers();
        int customerId = ReadId("ID klienta: ");
        int id = rentals.RentBike(customerId, bikeId);
        Console.WriteLine($"Rozpoczęto wypożyczenie #{id}.");
    }

    private void ReturnBike()
    {
        var active = rentals.GetRentals(activeOnly: true);
        if (active.Count == 0)
        {
            Console.WriteLine("Brak aktywnych wypożyczeń.");
            return;
        }

        ShowRentals(active);
        int rentalId = ReadId("ID wypożyczenia: ");
        ShowStations();
        int stationId = ReadId("ID punktu zwrotu: ");
        decimal price = rentals.ReturnBike(rentalId, stationId);
        Console.WriteLine($"Przyjęto zwrot. Do zapłaty {price:F2} zł.");
    }

    private static void ShowRentals(IReadOnlyList<RentalDto> list)
    {
        if (list.Count == 0)
            Console.WriteLine("Brak wypożyczeń.");

        foreach (var rental in list)
        {
            Console.WriteLine($"#{rental.Id} {rental.CustomerName} — {rental.BikeModel}");
            Console.WriteLine($"  Wydanie: {rental.StartStation}, {rental.StartUtc.ToLocalTime():dd.MM.yyyy HH:mm}");
            if (rental.EndUtc is DateTime end)
                Console.WriteLine($"  Zwrot: {rental.ReturnStation}, {end.ToLocalTime():dd.MM.yyyy HH:mm} — {rental.TotalPrice:F2} zł");
            else
                Console.WriteLine("  W trakcie");
        }
    }

    private void ShowOverview()
    {
        var summary = statistics.GetOverview();
        Console.WriteLine($"Rowery: {summary.TotalBikes} | dostępne: {summary.AvailableBikes} | wypożyczone: {summary.RentedBikes}");
        Console.WriteLine($"Wypożyczenia aktywne: {summary.ActiveRentals} | zakończone: {summary.CompletedRentals}");
        Console.WriteLine($"Średnia stawka: {summary.AverageHourlyRate:F2} zł/h | przychód: {summary.Revenue:F2} zł");
        if (summary.MostExpensiveBike is BikeDto bike)
            Console.WriteLine($"Najwyższa stawka: {bike.Model} — {bike.HourlyRate:F2} zł/h");
    }

    private void ShowGroupedStatistics()
    {
        var groups = statistics.GetGroupedStatistics();
        Console.WriteLine("Według typu roweru");
        foreach (var group in groups.Bikes)
            Console.WriteLine($"  {group.Type.ToDisplayName()} — {group.Available}/{group.Total} dostępnych, średnio {group.AverageHourlyRate:F2} zł/h");

        Console.WriteLine("Według punktu wydania");
        foreach (var group in groups.Stations)
            Console.WriteLine($"  #{group.Id} {group.Name} — {group.Completed}/{group.Rentals} zakończonych, {group.Revenue:F2} zł");

        Console.WriteLine("Według klienta");
        foreach (var group in groups.Customers)
            Console.WriteLine($"  #{group.Id} {group.Name} — wypożyczenia: {group.Rentals}, wydatki: {group.Spending:F2} zł");

        if (groups.Stations.Count == 0)
            Console.WriteLine("Brak wypożyczeń do podsumowania.");
    }

    private static int ReadId(string label) =>
        int.TryParse(Prompt(label), out int id) && id > 0
            ? id
            : throw new ArgumentException("Podaj dodatnią liczbę całkowitą.");

    private static string Prompt(string label)
    {
        Console.Write(label);
        return ReadLine();
    }

    private static string ReadLine() => Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
}
