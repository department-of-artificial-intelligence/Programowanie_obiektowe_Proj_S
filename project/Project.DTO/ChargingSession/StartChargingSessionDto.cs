namespace Project.DTO.ChargingSession
{
    public class StartChargingSessionDto
    {
        public Guid UserId { get; set; }
        public Guid CarId { get; set; }
        public Guid StationId { get; set; }
    }
}
