using Project.DTO.ChargingStation;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class StationsMenu : Menu
{
    private readonly ChargingStationApplicationService _stations;
    private readonly EntityPicker _picker;

    public StationsMenu(ChargingStationApplicationService stations, EntityPicker picker)
    {
        _stations = stations;
        _picker = picker;

        Items =
        [
            new("List stations", ListAsync),
            new("Add station", AddAsync),
            new("Edit station", EditAsync),
            new("Set station out of service",
                () => ChangeStatusAsync(_stations.SetOutOfServiceAsync, "Station is now out of service.")),
            new("Set station available",
                () => ChangeStatusAsync(_stations.SetAvailableAsync, "Station is now available.")),
            new("Delete station", DeleteAsync)
        ];
    }

    protected override string Title => "Charging stations";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task ListAsync() =>
        ConsoleOutput.PrintList(
            await _stations.GetAllAsync(),
            "No charging stations yet.",
            DisplayLabels.Station);

    private async Task AddAsync()
    {
        Console.WriteLine();

        var created = await _stations.CreateAsync(new CreateChargingStationDto
        {
            Name = ConsoleInput.ReadText("Name"),
            Address = ConsoleInput.ReadText("Address"),
            PowerKW = ConsoleInput.ReadPositiveDecimal("Power (kW)")
        });

        ConsoleOutput.Success($"Station added: {DisplayLabels.Station(created)}");
    }

    private async Task EditAsync()
    {
        var station = _picker.PickStation(await _stations.GetAllAsync());
        if (station == null)
            return;

        Console.WriteLine("Press Enter to keep the current value.");

        bool updated = await _stations.UpdateAsync(new UpdateChargingStationDto
        {
            StationId = station.StationId,
            Name = ConsoleInput.ReadText("Name", station.Name),
            Address = ConsoleInput.ReadText("Address", station.Address),
            PowerKW = ConsoleInput.ReadPositiveDecimal("Power (kW)", station.PowerKW)
        });

        if (updated)
            ConsoleOutput.Success("Station updated.");
        else
            ConsoleOutput.Error("Station not found.");
    }

    // Shared by "out of service" and "available": pick a station, then apply the change.
    private async Task ChangeStatusAsync(Func<Guid, Task<bool>> change, string successMessage)
    {
        var station = _picker.PickStation(await _stations.GetAllAsync());
        if (station == null)
            return;

        if (await change(station.StationId))
            ConsoleOutput.Success(successMessage);
        else
            ConsoleOutput.Error("Station not found.");
    }

    private async Task DeleteAsync()
    {
        var station = _picker.PickStation(await _stations.GetAllAsync());
        if (station == null || !ConsoleInput.Confirm($"Delete station '{station.Name}'?"))
            return;

        if (await _stations.DeleteAsync(station.StationId))
            ConsoleOutput.Success("Station deleted.");
        else
            ConsoleOutput.Error("Station not found.");
    }
}
