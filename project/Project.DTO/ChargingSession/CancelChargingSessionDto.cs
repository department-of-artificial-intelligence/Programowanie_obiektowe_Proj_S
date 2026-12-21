namespace Project.DTO.ChargingSession
{
    public class CancelChargingSessionDto
    {
        public Guid SessionId { get; set; }
        public Guid StationId { get; set; }
    }
}
