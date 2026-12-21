using Model;
using Services.DTO;

namespace Services.Mapping;

public static class CustomerMapping
{
    public static CustomerDto ToDto(this Customer customer) =>
        new() { Id = customer.Id, FirstName = customer.FirstName, LastName = customer.LastName, Email = customer.Email };

    public static Customer ToEntity(this CreateCustomerDto dto) =>
        new() { FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email };
}
