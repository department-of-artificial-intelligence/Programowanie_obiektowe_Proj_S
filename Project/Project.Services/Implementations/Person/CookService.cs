using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class CookService : EmployeeService, ICookService
{
    public Cook Create(ContactInfo contact, DateOnly hireDate, decimal salary)
    {
        ValidateEmployee(contact, hireDate, salary);

        return new Cook(contact, hireDate, salary);
    }
}
