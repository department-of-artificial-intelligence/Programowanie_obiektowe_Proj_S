using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public abstract class EmployeeService : IEmployeeService
{
    public void ValidateEmployee(ContactInfo contact, DateOnly hireDate, decimal salary)
    {
        ArgumentNullException.ThrowIfNull(contact);
        if (salary <= 0)
            throw new ArgumentOutOfRangeException(nameof(salary), "Stawka musi być większa niż 0.");
        if (hireDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Data zatrudnienia nie może być w przyszłości.", nameof(hireDate));
    }

    protected void AddBonus(Employee employee, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Premia musi być większa od 0.");

        employee.Bonus += amount;
    }
}
