using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface IEmployeeService
{
    void ValidateEmployee(ContactInfo contact, DateOnly hireDate, decimal salary);
}
