namespace Project.DTO.ChargingSession
{
    public class FinishChargingSessionDto
    {
        public Guid UserId { get; set; }
        public Guid SessionId { get; set; }
        public Guid StationId { get; set; }

        public decimal EnergyConsumedKWh { get; set; }
        public decimal PricePerKWh { get; set; }
    }
}
