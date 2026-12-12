using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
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

    public List<EmployeeResult> GetEmployees() => _db.Employees
        .AsNoTracking()
        .Include(employee => employee.EmploymentHistory)
        .OrderBy(employee => employee.Id)
        .AsEnumerable()
        .Select(employee =>
        {
            Employment? active = employee.GetActiveEmployment();
            return new EmployeeResult(employee.Id, employee.ToString(), active?.CinemaId, active?.Position);
        })
        .ToList();

    public int? HireNewEmployee(NewEmployeeDto employee, EmploymentDto employment)
    {
        if (string.IsNullOrWhiteSpace(employee.FirstName) || string.IsNullOrWhiteSpace(employee.LastName))
            return null;

        int lastId = _db.Employees.Max(item => (int?)item.Id) ?? 0;
        if (lastId == int.MaxValue)
            return null;

        Employee newEmployee = new Employee(lastId + 1, employee.FirstName, employee.LastName);
        if (!PrepareEmployment(newEmployee, employment))
            return null;

        _db.Employees.Add(newEmployee);
        return _db.SaveChanges() > 0 ? newEmployee.Id : null;
    }

    public int? HireEmployee(int employeeId, EmploymentDto employment)
    {
        Employee? employee = FindEmployee(employeeId);
        if (employee == null || !PrepareEmployment(employee, employment))
            return null;

        return _db.SaveChanges() > 0 ? employee.Id : null;
    }

    public bool FireEmployee(int employeeId, DateTime endDate)
    {
        Employee? employee = FindEmployee(employeeId);
        return employee != null && employee.EndCurrentEmployment(endDate) && _db.SaveChanges() > 0;
    }

    private Employee? FindEmployee(int employeeId) => _db.Employees
        .Include(employee => employee.EmploymentHistory)
        .SingleOrDefault(employee => employee.Id == employeeId);

    private bool PrepareEmployment(Employee employee, EmploymentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Position) || dto.Salary <= 0 || employee.IsEmployed)
            return false;

        Cinema? cinema = _db.Cinemas.Find(dto.CinemaId);
        if (cinema == null || !cinema.IsActive)
            return false;

        int lastId = _db.Employments.Max(item => (int?)item.Id) ?? 0;
        if (lastId == int.MaxValue)
            return false;

        return employee.AddEmployment(new Employment(lastId + 1, employee, cinema, dto.Position, dto.Salary, dto.StartDate));
    }
}
