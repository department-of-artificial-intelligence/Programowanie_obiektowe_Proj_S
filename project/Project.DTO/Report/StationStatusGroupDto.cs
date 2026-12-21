using Project.DTO.ChargingStation;

namespace Project.DTO.Report
{
    public class StationStatusGroupDto
    {
        public string Status { get; set; } = string.Empty;
        public List<ChargingStationDto> Stations { get; set; } = new();
    }
}
