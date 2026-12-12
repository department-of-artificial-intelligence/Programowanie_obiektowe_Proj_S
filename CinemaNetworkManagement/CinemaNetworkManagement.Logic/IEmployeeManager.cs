using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public interface IEmployeeManager
{
    List<Employee> GetEmployees();
    bool HireNewEmployee(int employmentId, Employee employee, int cinemaId, string position, decimal salary, DateTime startDate);
    bool HireEmployee(int employmentId, int employeeId, int cinemaId, string position, decimal salary, DateTime startDate);
    bool FireEmployee(int employeeId, DateTime endDate);
}
