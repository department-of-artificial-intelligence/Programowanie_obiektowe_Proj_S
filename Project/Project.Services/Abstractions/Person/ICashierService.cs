using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface ICashierService : IEmployeeService
{
    Cashier Create(ContactInfo contact, DateOnly hireDate, decimal salary);
    void AddTip(Cashier cashier, decimal amount);
}
