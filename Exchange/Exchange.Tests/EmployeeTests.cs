using Exchange.Model.DataModels;
using Exchange.Model.Enums;

namespace Exchange.Tests;

public class EmployeeTests {
    [Fact]
    public void Cashier_UsesDefaultLimit() {
        Employee employee = new Cashier();

        Assert.Equal(EmployeeRole.Cashier, employee.Role);
        Assert.Equal(10_000m, employee.TransactionLimitPln);
    }

    [Fact]
    public void BranchManager_OverridesLimit() {
        Employee employee = new BranchManager();

        Assert.Equal(EmployeeRole.BranchManager, employee.Role);
        Assert.Equal(1_000_000m, employee.TransactionLimitPln);
    }

    [Fact]
    public void NetworkAdmin_HasZeroLimit() {
        Employee employee = new NetworkAdmin();

        Assert.Equal(EmployeeRole.NetworkAdmin, employee.Role);
        Assert.Equal(0m, employee.TransactionLimitPln);
    }
}