using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Logic;

public class EmployeeManager
{
    private readonly ISourceEmployee _employees;
    private readonly ICinemasSource _cinemas;

    public EmployeeManager(ISourceEmployee employees, ICinemasSource cinemas)
    {
        _employees = employees;
        _cinemas = cinemas;
    }

    public List<Employee> GetEmployees() => _employees.AllEmployees();

    public bool AddEmployee(Employee employee) =>
        employee.Id > 0 && !string.IsNullOrWhiteSpace(employee.FirstName) &&
        !string.IsNullOrWhiteSpace(employee.LastName) && _employees.AddEmployee(employee);

    public bool HireEmployee(int employmentId, int employeeId, int cinemaId, string position,
        decimal salary, DateTime startDate)
    {
        if (employmentId <= 0 || string.IsNullOrWhiteSpace(position) || salary <= 0)
            return false;

        List<Employee> employees = GetEmployees();
        Employee? employee = employees.Find(item => item.Id == employeeId);
        if (employee == null || employee.IsEmployed ||
            employees.Any(item => item.EmploymentHistory.Exists(agreement => agreement.Id == employmentId)))
            return false;

        Cinema? cinema = _cinemas.AllCinemas().Find(item => item.Id == cinemaId && item.IsActive);
        if (cinema == null)
            return false;

        Employment employment = new Employment(employmentId, employee, cinema, position, salary, startDate);
        return employee.AddEmployment(employment) && _employees.UpdateEmployee(employee);
    }

    public bool FireEmployee(int employeeId, DateTime endDate)
    {
        Employee? employee = GetEmployees().Find(item => item.Id == employeeId);
        return employee != null && employee.EndCurrentEmployment(endDate) && _employees.UpdateEmployee(employee);
    }
}
