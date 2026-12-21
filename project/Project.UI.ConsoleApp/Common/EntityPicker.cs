using Project.DTO.Car;
using Project.DTO.ChargingStation;
using Project.DTO.User;
using Project.Logic.Services;

namespace Project.UI.ConsoleApp.Common;

// Lets the user choose a user, car or station from a numbered list.
internal sealed class EntityPicker
{
    private readonly UserApplicationService _users;

    public EntityPicker(UserApplicationService users)
    {
        _users = users;
    }

    public async Task<UserDto?> PickUserAsync(string title = "Select a user:") =>
        ConsoleInput.Pick(
            title,
            await _users.GetAllAsync(),
            DisplayLabels.User,
            "No users yet. Create a user first.");

    public CarDto? PickCar(IReadOnlyList<CarDto> cars, string title = "Select a car:") =>
        ConsoleInput.Pick(title, cars, DisplayLabels.Car, "No cars available.");

    public ChargingStationDto? PickStation(
        IReadOnlyList<ChargingStationDto> stations,
        string title = "Select a station:") =>
        ConsoleInput.Pick(title, stations, DisplayLabels.Station, "No stations available.");
}
