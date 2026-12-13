using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface ICookService : IEmployeeService
{
    Cook Create(ContactInfo contact, DateOnly hireDate, decimal salary);
}
