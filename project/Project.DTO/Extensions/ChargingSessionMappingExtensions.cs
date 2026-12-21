
namespace Project.DTO.Extensions
{
    using Project.DTO.ChargingSession;
    using Project.Model.Interfaces;

    public static class ChargingSessionMappingExtensions
    {
        // Mapped from the interface so that both persisted entities and the
        // sessions returned by the domain service can be converted.
        public static ChargingSessionDto ToDto(
            this IChargingSession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            return new ChargingSessionDto
            {
                SessionId = session.SessionId,
                UserId = session.UserId,
                CarId = session.CarId,
                StationId = session.StationId,
                StartedAt = session.StartedAt,
                FinishedAt = session.FinishedAt,
                EnergyConsumedKWh = session.EnergyConsumedKWh,
                TotalCost = session.TotalCost,
                Status = session.Status.ToString()
            };
        }
    }
}
