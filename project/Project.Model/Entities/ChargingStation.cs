using Project.Model.Enums;
using Project.Model.Interfaces;

namespace Project.Model.Entities
{
    public sealed class ChargingStation : IChargingStation
    {
        public Guid StationId { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public decimal PowerKW { get; private set; }
        public ChargingStationStatus Status { get; private set; }

        public ChargingStation(string name, string address, decimal powerKW)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Incorrect name. Name is required.");
            if (string.IsNullOrWhiteSpace(address)) 
                throw new ArgumentException("Incorrect address. Address is required.");
            if (powerKW <= 0) 
                throw new ArgumentOutOfRangeException(nameof(powerKW), "Incorrect power. Power must be greater than 0 kW.");

            Name = name;
            Address = address;
            PowerKW = powerKW;

            Status = ChargingStationStatus.Available;
        }

        private ChargingStation()
        {
            Name = string.Empty;
            Address = string.Empty;
        }

        public void UpdateDetails(
            string name,
            string address,
            decimal powerKW)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Incorrect name. Name is required.");

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Incorrect address. Address is required.");

            if (powerKW <= 0)
                throw new ArgumentOutOfRangeException(nameof(powerKW), "Incorrect power. Power must be greater than 0 kW.");

            Name = name;
            Address = address;
            PowerKW = powerKW;
        }

        public bool StartCharging()
        {
            if (Status != ChargingStationStatus.Available)
                return false;

            Status = ChargingStationStatus.InUse;
            return true;
        }

        public void StopCharging()
        {
            if (Status != ChargingStationStatus.InUse)
                throw new InvalidOperationException("The station is not currently in use.");

            Status = ChargingStationStatus.Available;
        }

        public void SetOutOfService()
        {
            if (Status == ChargingStationStatus.InUse)
                throw new InvalidOperationException("A station that is in use cannot be set out of service.");

            Status = ChargingStationStatus.OutOfService;
        }

        public void SetAvailable()
        {
            if (Status == ChargingStationStatus.InUse)
                throw new InvalidOperationException("A station that is in use cannot be set available.");

            Status = ChargingStationStatus.Available;
        }
    }
}
