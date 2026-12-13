using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class GuestCustomerService : IGuestCustomerService
{
    public GuestCustomer Create()
    {
        return new GuestCustomer();
    }
}
