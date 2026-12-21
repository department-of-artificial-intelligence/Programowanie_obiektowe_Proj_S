using Project.DTO.Car;
using Project.Logic.Services;
using Project.UI.ConsoleApp.Common;

namespace Project.UI.ConsoleApp.Menus;

internal sealed class CarsMenu : Menu
{
    private readonly CarApplicationService _cars;
    private readonly UserApplicationService _users;
    private readonly EntityPicker _picker;

    public CarsMenu(
        CarApplicationService cars,
        UserApplicationService users,
        EntityPicker picker)
    {
        _cars = cars;
        _users = users;
        _picker = picker;

        Items =
        [
            new("List cars", ListAsync),
            new("Add car", AddAsync),
            new("Edit car", EditAsync),
            new("Delete car", DeleteAsync),
            new("Deactivate car", DeactivateAsync),
            new("Activate car", ActivateAsync)
        ];
    }

    protected override string Title => "Cars";

    protected override IReadOnlyList<MenuItem> Items { get; }

    private async Task ListAsync()
    {
        var owners = (await _users.GetAllAsync()).ToDictionary(user => user.UserId);

        ConsoleOutput.PrintList(await _cars.GetAllAsync(), "No cars yet.", car =>
        {
            string owner = owners.TryGetValue(car.OwnerId, out var found) ? found.Name : "unknown";
            return $"{DisplayLabels.Car(car)}  (owner: {owner})";
        });
    }

    private async Task AddAsync()
    {
        var owner = await _picker.PickUserAsync("Select the car owner:");
        if (owner == null)
            return;

        var created = await _cars.CreateAsync(new CreateCarDto
        {
            OwnerId = owner.UserId,
            Brand = ConsoleInput.ReadText("Brand"),
            Model = ConsoleInput.ReadText("Model"),
            BatteryCapacityKWh = ConsoleInput.ReadPositiveDecimal("Battery capacity (kWh)")
        });

        ConsoleOutput.Success($"Car added: {DisplayLabels.Car(created)}");
    }

    private async Task EditAsync()
    {
        var car = _picker.PickCar(await _cars.GetAllAsync());
        if (car == null)
            return;

        Console.WriteLine("Press Enter to keep the current value.");

        bool updated = await _cars.UpdateAsync(new UpdateCarDto
        {
            CarId = car.CarId,
            Brand = ConsoleInput.ReadText("Brand", car.Brand),
            Model = ConsoleInput.ReadText("Model", car.Model),
            BatteryCapacityKWh = ConsoleInput.ReadPositiveDecimal(
                "Battery capacity (kWh)",
                car.BatteryCapacityKWh)
        });

        if (updated)
            ConsoleOutput.Success("Car updated.");
        else
            ConsoleOutput.Error("Car not found.");
    }

    private async Task DeleteAsync()
    {
        var car = _picker.PickCar(await _cars.GetAllAsync());
        if (car == null || !ConsoleInput.Confirm($"Delete car '{car.Brand} {car.Model}'?"))
            return;

        if (await _cars.DeleteAsync(car.CarId))
            ConsoleOutput.Success("Car deleted.");
        else
            ConsoleOutput.Error("Car not found.");
    }

    private async Task DeactivateAsync()
    {
        var car = _picker.PickCar(await _cars.GetAllAsync());
        if (car == null || !ConsoleInput.Confirm($"Deactivate car '{car.Brand} {car.Model}'?"))
            return;

        if (await _cars.DeactivateAsync(car.CarId))
            ConsoleOutput.Success("Car deactivated.");
        else
            ConsoleOutput.Error("Car not found.");
    }

    private async Task ActivateAsync()
    {
        var car = _picker.PickCar(await _cars.GetAllAsync());
        if (car == null)
            return;

        if (await _cars.ActivateAsync(car.CarId))
            ConsoleOutput.Success("Car activated.");
        else
            ConsoleOutput.Error("Car not found.");
    }
}
