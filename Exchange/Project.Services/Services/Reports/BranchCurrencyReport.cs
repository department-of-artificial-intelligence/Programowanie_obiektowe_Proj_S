using Exchange.Model.DataModels;

namespace Exchange.Services.Reports;

public class BranchCurrencyReport : ReportBase {
    public override string Title => "Zestawienie według oddziału i waluty";
    protected override string GetGroupKey(Transaction transaction) => 
        $"{transaction.Branch.City} / {transaction.ForeignCurrency.Code}";
}
