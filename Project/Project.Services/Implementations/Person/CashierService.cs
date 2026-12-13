using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class CashierService : EmployeeService, ICashierService
{
    public Cashier Create(ContactInfo contact, DateOnly hireDate, decimal salary)
    {
        ValidateEmployee(contact, hireDate, salary);

        return new Cashier(contact, hireDate, salary);
    }

    public void AddTip(Cashier cashier, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(cashier);
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Napiwek musi być większy od 0.");

        cashier.TipsTotal += amount;
    }
}
