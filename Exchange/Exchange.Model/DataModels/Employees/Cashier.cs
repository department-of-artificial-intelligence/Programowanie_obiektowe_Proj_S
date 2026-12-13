using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class Cashier : Employee{
    public override EmployeeRole Role => EmployeeRole.Cashier;
}
