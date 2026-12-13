using Exchange.Model.DataModels;
using Exchange.Services.Interfaces.Reports;

namespace Exchange.Services.Reports;

public abstract class ReportBase : IReport {
    public abstract string Title { get; }
    protected abstract string GetGroupKey(Transaction transaction);

    public List<ReportRow> Build(IEnumerable<Transaction> transactions) =>
        transactions.GroupBy(GetGroupKey).Select(g => new ReportRow(
            g.Key,
            g.Count(),
            g.Sum(x => x.ValueInPln),
            g.Average(x => x.ValueInPln)))
        .OrderByDescending(x => x.TotalValuePln)
        .ThenBy(x => x.Label)
        .ToList();
}
