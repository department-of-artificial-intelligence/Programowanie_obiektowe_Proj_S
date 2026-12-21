namespace Project.Model.Interfaces
{
    public interface ICar
    {
        Guid CarId { get; }
        Guid OwnerId { get; }
        string Brand { get; }
        string Model { get; }
        decimal BatteryCapacityKWh { get; }
        bool IsActive { get; }
    }
}
