using CinemaNetworkManagement.Model;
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
}
