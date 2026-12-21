namespace Project.DTO.ChargingStation
{
    public class CreateChargingStationDto
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal PowerKW { get; set; }
    }
}
