using Exchange.DTO.Results;
using Exchange.Services.Interfaces;
using Exchange.Services.Interfaces.Reports;
using Exchange.Services.Mapping;
using Exchange.Services.Reports;

namespace Exchange.Services;

public class ReportService : IReportService {
    private readonly ITransactionHistory _history;
    private readonly List<IReport> _reports;

    public ReportService(ITransactionHistory history, IEnumerable<IReport> reports) {
        _history = history;
        _reports = reports.ToList();
    }

    public List<ReportDto> GetReports() =>
        _reports.Select((report, index) => new ReportDto {
            Id = index + 1,
            Title = report.Title
        }).ToList();
    public List<ReportRowDto> Generate(int reportId) {
        if (reportId < 1 || reportId > _reports.Count)
            throw new InvalidOperationException($"Nie ma raportu o numerze {reportId}");

        return _reports[reportId - 1]
            .Build(_history.Transactions)
            .Select(r => r.ToDto())
            .ToList();
    }
}
