using CinemaNetworkManagement.Dal;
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
        Employee employee = new Employee(1, "Jan", "Kowalski");
        Cinema firstCinema = new Cinema(1, "Centrum", "Czestochowa", "Kinowa 1");
        Cinema secondCinema = new Cinema(2, "Polnoc", "Czestochowa", "Kinowa 2");
        Employment first = new Employment(1, employee, firstCinema, "Kasjer", 4500m, start);
        Employment second = new Employment(2, employee, secondCinema, "Kasjer", 4500m, end);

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
    public void CinemaCanBeRemovedOnlyAfterItsActiveEmploymentEnds()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using CinemaDbContext db = new CinemaDbContext(options);
        Cinema cinema = new Cinema(1, "Centrum", "Czestochowa", "Kinowa 1");
        Employee employee = new Employee(1, "Jan", "Kowalski");
        DateTime start = new DateTime(2026, 12, 1);
        db.Cinemas.Add(cinema);
        db.SaveChanges();
        EmployeeManager employees = new EmployeeManager(db);
        CinemaNetwork network = new CinemaNetwork(db);

        Assert.True(employees.HireNewEmployee(1, employee, cinema.Id, "Kasjer", 4500m, start));
        Assert.Equal(CinemaDeactivationResult.ActiveEmployments, network.DeactivateCinema(cinema.Id));
        Assert.True(cinema.IsActive);
        Assert.True(employees.FireEmployee(employee.Id, start.AddDays(1)));
        Assert.Equal(CinemaDeactivationResult.Removed, network.DeactivateCinema(cinema.Id));
        db.ChangeTracker.Clear();

        Assert.False(Assert.Single(db.Cinemas).IsActive);
        Assert.Equal(start.AddDays(1), Assert.Single(db.Employments).EndDate);
    }
}
