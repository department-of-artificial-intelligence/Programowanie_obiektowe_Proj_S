namespace Project.DTO.ChargingStation
{
    public class UpdateChargingStationDto
    {
        public Guid StationId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal PowerKW { get; set; }
    }
}
