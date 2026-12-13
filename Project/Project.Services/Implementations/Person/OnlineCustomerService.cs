using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class OnlineCustomerService : IOnlineCustomerService
{
    public OnlineCustomer Create(ContactInfo contact)
    {
        ArgumentNullException.ThrowIfNull(contact);

        return new OnlineCustomer(contact);
    }
}
