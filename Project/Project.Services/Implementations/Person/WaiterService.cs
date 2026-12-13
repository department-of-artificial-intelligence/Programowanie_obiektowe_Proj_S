using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class WaiterService : EmployeeService, IWaiterService
{
    public Waiter Create(ContactInfo contact, DateOnly hireDate, decimal salary)
    {
        ValidateEmployee(contact, hireDate, salary);

        return new Waiter(contact, hireDate, salary);
    }

    public void AddTip(Waiter waiter, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(waiter);
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Napiwek musi być większy od 0.");

        waiter.TipsTotal += amount;
    }
}
