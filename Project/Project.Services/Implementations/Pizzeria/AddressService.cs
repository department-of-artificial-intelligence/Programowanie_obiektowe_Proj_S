using Project.Models.Pizzeria;
using Project.Services.Abstractions.Pizzeria;

namespace Project.Services.Implementations.Pizzeria;

public class AddressService : IAddressService
{
    public Address Create(string city, string street, string number)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("Miasto jest wymagane.", nameof(city));
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Ulica jest wymagana.", nameof(street));
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Numer jest wymagany.", nameof(number));

        return new Address(city.Trim(), street.Trim(), number.Trim());
    }
}
