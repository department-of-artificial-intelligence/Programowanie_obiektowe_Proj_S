using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Pizzeria;
using Project.Services.Abstractions.Pizzeria;

namespace Project.Services.Implementations.Pizzeria;

public class BranchService : IBranchService
{
    public Branch Create(Address address, Manager manager)
    {
        ArgumentNullException.ThrowIfNull(address);
        ArgumentNullException.ThrowIfNull(manager);

        return new Branch(address, manager);
    }

    public void Hire(Branch branch, Employee employee)
    {
        ArgumentNullException.ThrowIfNull(branch);
        ArgumentNullException.ThrowIfNull(employee);
        if (employee is Manager)
            throw new ArgumentException("Managera ustawia się przy tworzeniu oddziału lub przez metodę ChangeManager.");
        if (branch.Employees.Contains(employee))
            throw new InvalidOperationException("Ten pracownik już pracuje w oddziale.");

        branch.Employees.Add(employee);
    }

    public void Fire(Branch branch, Employee employee)
    {
        ArgumentNullException.ThrowIfNull(branch);
        ArgumentNullException.ThrowIfNull(employee);
        if (employee is Manager)
            throw new ArgumentException("Nie można tak po prostu zwolnić managera.");
        if (!branch.Employees.Remove(employee))
            throw new InvalidOperationException("Tego pracownika nie ma w oddziale.");
    }

    public void AddOrder(Branch branch, Order order)
    {
        ArgumentNullException.ThrowIfNull(branch);
        ArgumentNullException.ThrowIfNull(order);
        if (order is LocalOrder l && !branch.Employees.Contains(l.TakenBy))
            throw new InvalidOperationException("Zamówienie przyjął pracownik spoza tego oddziału.");

        branch.Orders.Add(order);
    }

    public void ChangeManager(Branch branch, Manager newManager)
    {
        ArgumentNullException.ThrowIfNull(branch);
        ArgumentNullException.ThrowIfNull(newManager);

        branch.Manager = newManager;
    }
}
