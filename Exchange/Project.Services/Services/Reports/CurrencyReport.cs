using Exchange.Model.DataModels;

namespace Exchange.Services.Reports;

public class CurrencyReport : ReportBase {
    public override string Title => "Zestawienie według waluty";
    protected override string GetGroupKey(Transaction transaction) =>
        transaction.ForeignCurrency.Code;
}
