namespace Project.DTO.ChargingSession
{
    public class ChargingSessionDto
    {
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; }
        public Guid CarId { get; set; }
        public Guid StationId { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        public decimal EnergyConsumedKWh { get; set; }
        public decimal TotalCost { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
