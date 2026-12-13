using Project.Models.Person;
using Project.Services.Abstractions.Person;

namespace Project.Services.Implementations.Person;

public class ContactInfoService : IContactInfoService
{
    public ContactInfo Create(string firstName, string lastName, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Imię jest wymagane.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Nazwisko jest wymagane.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Telefon jest wymagany.", nameof(phone));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Niepoprawny email.", nameof(email));

        return new ContactInfo(firstName.Trim(), lastName.Trim(), phone.Trim(), email.Trim());
    }
}
