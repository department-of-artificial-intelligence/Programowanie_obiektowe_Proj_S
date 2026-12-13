using Exchange.Model.DataModels;

namespace Exchange.Services.Reports;

public class DailyReport : ReportBase {
    public override string Title => "Zestawienie według dnia";
    protected override string GetGroupKey(Transaction transaction) =>
        transaction.Date.ToString("yyyy-MM-dd");
}
