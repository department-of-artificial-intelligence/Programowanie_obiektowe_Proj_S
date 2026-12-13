using Exchange.Model.Enums;

namespace Exchange.DTO.DTOs;

public class CreateEmployeeDto {
    public required int BranchId { get; set; }
    public required EmployeeRole Role { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
}
