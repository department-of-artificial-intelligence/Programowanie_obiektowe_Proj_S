using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface IOnlineCustomerService
{
    OnlineCustomer Create(ContactInfo contact);
}
