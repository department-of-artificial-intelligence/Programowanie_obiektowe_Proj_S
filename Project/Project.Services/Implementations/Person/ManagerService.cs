using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class ManagerService : EmployeeService, IManagerService
{
    public Manager Create(ContactInfo contact, DateOnly hireDate, decimal salary)
    {
        ValidateEmployee(contact, hireDate, salary);

        return new Manager(contact, hireDate, salary);
    }

    public void GrantBonus(Manager manager, Employee employee, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(employee);
        if (employee == manager)
            throw new InvalidOperationException("Manager nie może przydzielić premii samemu sobie.");

        AddBonus(employee, amount);
    }
}
