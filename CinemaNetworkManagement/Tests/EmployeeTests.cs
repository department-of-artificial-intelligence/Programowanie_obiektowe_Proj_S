using CinemaNetworkManagement.Dal;
using CinemaNetworkManagement.DTO.DTOs;
using CinemaNetworkManagement.DTO.Results;
using CinemaNetworkManagement.Logic;
using CinemaNetworkManagement.Model;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaNetworkManagement.Tests;

public class EmployeeTests
{
    [Fact]
    public void RehireInAnotherCinemaKeepsBothContracts()
    {
        DateTime start = new DateTime(2026, 12, 1);
        DateTime end = start.AddDays(1);
        Employee employee = new Employee("Jan", "Kowalski");
        Cinema firstCinema = new Cinema("Centrum", "Czestochowa", "Kinowa 1");
        Cinema secondCinema = new Cinema("Polnoc", "Czestochowa", "Kinowa 2");
        Employment first = new Employment(employee, firstCinema, "Kasjer", 4500m, start);
        Employment second = new Employment(employee, secondCinema, "Kasjer", 4500m, end);

        Assert.False(employee.IsEmployed);
        Assert.True(employee.AddEmployment(first));
        Assert.True(employee.IsEmployed);
        Assert.False(employee.AddEmployment(second));
        Assert.True(employee.EndCurrentEmployment(end));
        Assert.False(employee.IsEmployed);
        Assert.True(employee.AddEmployment(second));

        Assert.Equal(2, employee.EmploymentHistory.Count);
        Assert.Equal(end, first.EndDate);
        Assert.Same(second, employee.GetActiveEmployment());
    }

    [Fact]
    public void SalaryMustBePositiveAndFitTheDatabaseColumn()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ICinemaNetwork network = new CinemaNetwork(db);
        IEmployeeManager employees = new EmployeeManager(db);
        Assert.Equal(1, network.AddCinema(new AddCinemaDto("Centrum", "Krakow", "Rynek 1")));
        NewEmployeeDto employee = new NewEmployeeDto("Jan", "Nowak");
        EmploymentDto tooHigh = new EmploymentDto(1, "Kasjer", 10_000_000_000_000_000m, DateTime.Today);
        EmploymentDto zero = new EmploymentDto(1, "Kasjer", 0m, DateTime.Today);
        EmploymentDto valid = new EmploymentDto(1, "Kasjer", 9_999_999_999_999_999.99m, DateTime.Today);

        Assert.Null(employees.HireNewEmployee(employee, tooHigh));
        Assert.Null(employees.HireNewEmployee(employee, zero));
        Assert.Empty(db.Employees);
        Assert.Empty(db.Employments);
        Assert.NotNull(employees.HireNewEmployee(employee, valid));
    }

    [Fact]
    public void CinemaCanBeRemovedOnlyAfterItsActiveEmploymentEnds()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        DateTime start = new DateTime(2026, 12, 1);
        IEmployeeManager employees = new EmployeeManager(db);
        ICinemaNetwork network = new CinemaNetwork(db);

        Assert.Equal(1, network.AddCinema(new AddCinemaDto("Centrum", "Czestochowa", "Kinowa 1")));
        CinemaResult cinema = Assert.Single(network.GetCinemas());
        NewEmployeeDto employee = new NewEmployeeDto("Jan", "Kowalski");
        EmploymentDto contract = new EmploymentDto(cinema.Id, "Kasjer", 4500m, start);
        Assert.Equal(1, employees.HireNewEmployee(employee, contract));
        EmployeeResult hired = Assert.Single(employees.GetEmployees());
        Assert.Equal(cinema.Id, hired.CinemaId);
        Assert.Equal("Kasjer", hired.Position);
        Assert.Contains("Kowalski", hired.Description);
        Assert.Equal(CinemaDeactivationResult.ActiveEmployments, network.DeactivateCinema(cinema.Id));
        Assert.True(Assert.Single(network.GetCinemas()).IsActive);
        Assert.True(employees.FireEmployee(hired.Id, start.AddDays(1)));
        Assert.Null(Assert.Single(employees.GetEmployees()).CinemaId);
        Assert.Equal(CinemaDeactivationResult.Removed, network.DeactivateCinema(cinema.Id));
        db.ChangeTracker.Clear();

        Assert.False(Assert.Single(db.Cinemas).IsActive);
        Assert.Equal(start.AddDays(1), Assert.Single(db.Employments).EndDate);
    }

    [Fact]
    public void RehiringUsesTheSameEmployeeIdAndCreatesANewContract()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        ICinemaNetwork network = new CinemaNetwork(db);
        IEmployeeManager employees = new EmployeeManager(db);
        DateTime start = new DateTime(2026, 12, 1);
        Assert.Equal(1, network.AddCinema(new AddCinemaDto("Centrum", "Krakow", "Rynek 1")));
        Assert.Equal(2, network.AddCinema(new AddCinemaDto("Polnoc", "Krakow", "Krotka 2")));
        Assert.Equal(1, employees.HireNewEmployee(new NewEmployeeDto("Ewa", "Nowak"),
            new EmploymentDto(1, "Kasjer", 4500m, start)));

        EmploymentDto next = new EmploymentDto(2, "Kierownik", 5500m, start.AddDays(2));
        Assert.Null(employees.HireEmployee(1, next));
        Assert.True(employees.FireEmployee(1, start.AddDays(1)));
        db.ChangeTracker.Clear();
        Assert.Equal(1, employees.HireEmployee(1, next));
        db.ChangeTracker.Clear();

        EmployeeResult employee = Assert.Single(employees.GetEmployees());
        Assert.Equal(2, employee.CinemaId);
        Assert.Equal("Kierownik", employee.Position);
        Assert.Equal(2, db.Employments.Count());
    }
}
