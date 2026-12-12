using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;

namespace CinemaNetworkManagement.Logic;

public interface IEmployeeManager
{
    List<EmployeeResult> GetEmployees();
    int? HireNewEmployee(NewEmployeeDto employee, EmploymentDto employment);
    int? HireEmployee(int employeeId, EmploymentDto employment);
    bool FireEmployee(int employeeId, DateTime endDate);
}
