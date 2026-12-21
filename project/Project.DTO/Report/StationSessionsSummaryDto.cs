namespace Project.DTO.Report
{
    public class StationSessionsSummaryDto
    {
        public Guid StationId { get; set; }
        public string StationName { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public int CompletedSessions { get; set; }
        public decimal TotalEnergyKWh { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
