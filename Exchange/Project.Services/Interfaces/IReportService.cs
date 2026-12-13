using Exchange.DTO.Results;


namespace Exchange.Services.Interfaces;

public interface IReportService {
    List<ReportDto> GetReports();
    List<ReportRowDto> Generate(int reportId);
}
