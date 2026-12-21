namespace Project.DTO.ChargingStation
{
    public class ChargingStationDto
    {
        public Guid StationId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal PowerKW { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
