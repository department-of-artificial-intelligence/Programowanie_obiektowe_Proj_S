using Project.Model.Enums;

namespace Project.Model.Interfaces
{
    public interface IChargingSession
    {
        Guid SessionId { get; }
        Guid UserId { get; }
        Guid CarId { get; }
        Guid StationId { get; }

        DateTime StartedAt { get; }
        DateTime? FinishedAt { get; }

        decimal EnergyConsumedKWh { get; }
        decimal TotalCost { get; }

        ChargingSessionStatus Status { get; }
    }
}
