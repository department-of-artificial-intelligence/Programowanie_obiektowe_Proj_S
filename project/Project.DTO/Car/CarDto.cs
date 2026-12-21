namespace Project.DTO.Car
{
    public class CarDto
    {
        public Guid CarId { get; set; }
        public Guid OwnerId { get; set; }

        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;

        public decimal BatteryCapacityKWh { get; set; }
        public bool IsActive { get; set; }
    }
}