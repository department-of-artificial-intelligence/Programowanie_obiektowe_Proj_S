using Exchange.Model.Enums;

namespace Exchange.DTO.Results;

public class EmployeeDto {
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public EmployeeRole Role { get; set; }

    public int? BranchId { get; set; }
    public string? BranchCity { get; set; }

    public decimal TransactionLimitPln { get; set; }
    public bool CanManageBranches { get; set; }
    public bool CanManageEmployees { get; set; }
}
