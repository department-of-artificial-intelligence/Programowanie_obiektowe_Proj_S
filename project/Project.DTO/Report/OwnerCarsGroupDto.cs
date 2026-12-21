using Project.DTO.Car;

namespace Project.DTO.Report
{
    public class OwnerCarsGroupDto
    {
        public Guid OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public List<CarDto> Cars { get; set; } = new();
    }
}
