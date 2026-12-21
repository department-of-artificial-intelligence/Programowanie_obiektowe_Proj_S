using Project.Model.Enums;
using Project.Model.Interfaces;

namespace Project.Model.Entities
{
    public sealed class ChargingSession : IChargingSession
    {
        public Guid SessionId { get; private set; } = Guid.NewGuid();

        public Guid UserId { get; private set; }
        public Guid CarId { get; private set; }
        public Guid StationId { get; private set; }

        public DateTime StartedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; private set; }

        public decimal EnergyConsumedKWh { get; private set; }
        public decimal TotalCost { get; private set; }

        public ChargingSessionStatus Status { get; private set; }

        public ChargingSession(Guid userId, Guid carId, Guid stationId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.");

            if (carId == Guid.Empty)
                throw new ArgumentException("Invalid car ID.");

            if (stationId == Guid.Empty)
                throw new ArgumentException("Invalid station ID.");

            UserId = userId;
            CarId = carId;
            StationId = stationId;

            Status = ChargingSessionStatus.Active;
        }

        private ChargingSession()
        {
        }

        public void Complete(decimal energyConsumedKWh, decimal pricePerKWh)
        {
            if (Status != ChargingSessionStatus.Active)
                throw new InvalidOperationException("Only an active session can be completed.");

            if (energyConsumedKWh <= 0)
                throw new ArgumentOutOfRangeException(nameof(energyConsumedKWh), "Energy consumed must be greater than 0.");

            if (pricePerKWh <= 0)
                throw new ArgumentOutOfRangeException(nameof(pricePerKWh), "Price per kWh must be greater than 0.");

            EnergyConsumedKWh = energyConsumedKWh;
            TotalCost = checked(energyConsumedKWh * pricePerKWh);

            FinishedAt = DateTime.UtcNow;
            Status = ChargingSessionStatus.Completed;
        }

        public void Cancel()
        {
            if (Status != ChargingSessionStatus.Active)
                throw new InvalidOperationException("Only an active session can be cancelled.");
            FinishedAt = DateTime.UtcNow;
            Status = ChargingSessionStatus.Cancelled;
        }
    }
}
