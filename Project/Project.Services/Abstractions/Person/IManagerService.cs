using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface IManagerService : IEmployeeService
{
    Manager Create(ContactInfo contact, DateOnly hireDate, decimal salary);
    void GrantBonus(Manager manager, Employee employee, decimal amount);
}
