using Project.DTO.Car;
using Project.DTO.ChargingStation;
using Project.DTO.User;

namespace Project.UI.ConsoleApp.Common;

// One-line text descriptions of entities, used in lists and pickers.
internal static class DisplayLabels
{
    public static string User(UserDto user) =>
        $"{user.Name} <{user.Email}>{InactiveSuffix(user.IsActive)}";

    public static string Car(CarDto car) =>
        $"{car.Brand} {car.Model}, {car.BatteryCapacityKWh:0.##} kWh{InactiveSuffix(car.IsActive)}";

    private static string InactiveSuffix(bool isActive) =>
        isActive ? string.Empty : " [inactive]";

    public static string Station(ChargingStationDto station) =>
        $"{station.Name}, {station.Address}, {station.PowerKW:0.##} kW [{station.Status}]";
}
