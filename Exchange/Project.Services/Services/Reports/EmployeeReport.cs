
using Exchange.Model.DataModels;
using Exchange.Services.Reports;

namespace Exchange.Services.Reports;

public class EmployeeReport : ReportBase {
    public override string Title => "Zestawienie według pracownika";
    protected override string GetGroupKey(Transaction transaction) =>
        transaction.Employee.FullName;
}
