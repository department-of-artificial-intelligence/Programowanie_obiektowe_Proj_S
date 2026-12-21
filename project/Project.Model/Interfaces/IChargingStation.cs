using Project.Model.Enums;

namespace Project.Model.Interfaces
{
    public interface IChargingStation
    {
        Guid StationId { get; }
        string Name { get; }
        string Address { get; }
        decimal PowerKW { get; }
        ChargingStationStatus Status { get; }

        bool StartCharging();
        void StopCharging();

        void SetOutOfService();
        void SetAvailable();
    }
}
