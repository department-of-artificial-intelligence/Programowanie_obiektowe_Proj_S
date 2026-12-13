using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public abstract class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public abstract EmployeeRole Role { get; }
    public Branch? Branch { get; set; }

    // Największa wartośc pojedynczej transakcji
    public virtual decimal TransactionLimitPln => 10000m;

    public string FullName => $"{FirstName} {LastName}";
    public virtual bool CanManageBranches => false;
    public virtual bool CanManageEmployees => false;

    public override string ToString()
    {
            return $"{Id} {FirstName} {LastName} {Branch}";
    }
}
