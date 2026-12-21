namespace Project.DTO.Car
{
    public class CreateCarDto
    {
        public Guid OwnerId { get; set; }

        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;

        public decimal BatteryCapacityKWh { get; set; }
    }
}