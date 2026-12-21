using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class ReportsMenu : Menu
{
    private readonly CarApplicationService _cars;
    private readonly ChargingStationApplicationService _stations;
    private readonly ChargingSessionApplicationService _sessions;

    public ReportsMenu(
        CarApplicationService cars,
        ChargingStationApplicationService stations,
        ChargingSessionApplicationService sessions)
    {
        _cars = cars;
        _stations = stations;
        _sessions = sessions;

        Items =
        [
            new("Cars grouped by owner", CarsByOwnerAsync),
            new("Stations grouped by status", StationsByStatusAsync),
            new("Sessions summary per station", SessionsByStationAsync)
        ];
    }

    protected override string Title => "Reports";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task CarsByOwnerAsync()
    {
        var groups = await _cars.GetGroupedByOwnerAsync();

        if (groups.Count == 0)
        {
            ConsoleOutput.Info("No cars yet.");
            return;
        }

        foreach (var group in groups)
        {
            Console.WriteLine();
            Console.WriteLine($"{group.OwnerName} ({group.Cars.Count} car(s))");

            foreach (var car in group.Cars)
                Console.WriteLine($"  - {DisplayLabels.Car(car)}");
        }
    }

    private async Task StationsByStatusAsync()
    {
        var groups = await _stations.GetGroupedByStatusAsync();

        if (groups.Count == 0)
        {
            ConsoleOutput.Info("No charging stations yet.");
            return;
        }

        foreach (var group in groups)
        {
            Console.WriteLine();
            Console.WriteLine($"{group.Status} ({group.Stations.Count})");

            foreach (var station in group.Stations)
                Console.WriteLine($"  - {station.Name}, {station.Address}, {station.PowerKW:0.##} kW");
        }
    }

    private async Task SessionsByStationAsync()
    {
        var summaries = await _sessions.GetSummaryByStationAsync();

        if (summaries.Count == 0)
        {
            ConsoleOutput.Info("No sessions yet.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine(
            "Station".PadRight(24) +
            "Sessions".PadLeft(10) +
            "Completed".PadLeft(11) +
            "Energy kWh".PadLeft(12) +
            "Revenue".PadLeft(12));

        foreach (var summary in summaries)
        {
            Console.WriteLine(
                $"{summary.StationName,-24}{summary.TotalSessions,10}" +
                $"{summary.CompletedSessions,11}{summary.TotalEnergyKWh,12:0.##}" +
                $"{summary.TotalRevenue,12:F2}");
        }
    }
}
