using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class BranchManager : Employee{
    public override EmployeeRole Role => EmployeeRole.BranchManager;

    public override decimal TransactionLimitPln => 1000000m;

    public override bool CanManageEmployees => true;
}
