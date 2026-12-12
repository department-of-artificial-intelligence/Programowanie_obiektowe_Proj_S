using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace CinemaNetworkManagement.Logic;

public class EmployeeManager : IEmployeeManager
{
    private readonly CinemaDbContext _db;

    public EmployeeManager(CinemaDbContext db)
    {
        _db = db;
    }

    public List<Employee> GetEmployees() => _db.Employees
        .Include(employee => employee.EmploymentHistory).ThenInclude(employment => employment.Cinema)
        .OrderBy(employee => employee.Id).ToList();

    public bool HireNewEmployee(int employmentId, Employee employee, int cinemaId, string position,
        decimal salary, DateTime startDate)
    {
        if (!IsValidEmployee(employee) || _db.Employees.Find(employee.Id) != null ||
            !PrepareEmployment(employmentId, employee, cinemaId, position, salary, startDate))
            return false;

        _db.Employees.Add(employee);
        return _db.SaveChanges() > 0;
    }

    public bool HireEmployee(int employmentId, int employeeId, int cinemaId, string position,
        decimal salary, DateTime startDate)
    {
        Employee? employee = GetEmployees().Find(item => item.Id == employeeId);
        return employee != null &&
            PrepareEmployment(employmentId, employee, cinemaId, position, salary, startDate) &&
            _db.SaveChanges() > 0;
    }

    public bool FireEmployee(int employeeId, DateTime endDate)
    {
        Employee? employee = GetEmployees().Find(item => item.Id == employeeId);
        return employee != null && employee.EndCurrentEmployment(endDate) && _db.SaveChanges() > 0;
    }

    private bool PrepareEmployment(int employmentId, Employee employee, int cinemaId,
        string position, decimal salary, DateTime startDate)
    {
        if (employmentId <= 0 || string.IsNullOrWhiteSpace(position) || salary <= 0 || employee.IsEmployed ||
            _db.Employments.Find(employmentId) != null)
            return false;

        Cinema? cinema = _db.Cinemas.Find(cinemaId);
        if (cinema == null || !cinema.IsActive)
            return false;

        return employee.AddEmployment(new Employment(employmentId, employee, cinema, position, salary, startDate));
    }

    private static bool IsValidEmployee(Employee employee) =>
        employee.Id > 0 && !string.IsNullOrWhiteSpace(employee.FirstName) &&
        !string.IsNullOrWhiteSpace(employee.LastName);
}
