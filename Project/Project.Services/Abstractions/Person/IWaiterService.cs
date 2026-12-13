using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface IWaiterService : IEmployeeService
{
    Waiter Create(ContactInfo contact, DateOnly hireDate, decimal salary);
    void AddTip(Waiter waiter, decimal amount);
}
