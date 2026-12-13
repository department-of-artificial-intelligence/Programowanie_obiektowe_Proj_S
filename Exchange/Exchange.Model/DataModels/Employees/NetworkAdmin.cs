using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class NetworkAdmin : Employee {
    public override EmployeeRole Role => EmployeeRole.NetworkAdmin;

    public override decimal TransactionLimitPln => 0m;

    public override bool CanManageEmployees => true;
    public override bool CanManageBranches => true;
}
