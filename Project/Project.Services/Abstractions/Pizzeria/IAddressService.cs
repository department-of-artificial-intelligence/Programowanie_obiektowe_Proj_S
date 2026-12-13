using Project.Models.Pizzeria;

namespace Project.Services.Abstractions.Pizzeria;

public interface IAddressService
{
    Address Create(string city, string street, string number);
}
