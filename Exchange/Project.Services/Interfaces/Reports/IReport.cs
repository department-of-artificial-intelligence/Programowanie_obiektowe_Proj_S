using Exchange.Services.Reports;
using Exchange.Model.DataModels;

namespace Exchange.Services.Interfaces.Reports;

public interface IReport {
    string Title { get; }
    List<ReportRow> Build(IEnumerable<Transaction> transactions);
}
