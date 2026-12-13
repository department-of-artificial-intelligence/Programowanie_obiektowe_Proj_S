using Exchange.Model.DataModels;

namespace Exchange.Services.Reports;

public class BranchReport : ReportBase {
    public override string Title => "Zestawienie według oddziału";
    protected override string GetGroupKey(Transaction transaction) =>
        transaction.Branch.City;
}
