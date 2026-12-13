using Project.Models.Person;

namespace Project.Services.Abstractions.Person;

public interface IContactInfoService
{
    ContactInfo Create(string firstName, string lastName, string phone, string email);
}
