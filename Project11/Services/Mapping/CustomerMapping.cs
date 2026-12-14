using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Customer;

namespace Services.Mapping
{
    public static class CustomerMapping
    {
        public static CustomerDto ToDto(this Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                DriverLicense = customer.DriverLicense,
            };
        }
        public static Customer ToEntity(this CreateCustomerDto dto)
        {
            return new Customer(dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber, dto.DriverLicense);
        }
        public static void UpdateEntity(this Customer customer, UpdateCustomerDto dto)
        {
            customer.FirstName = dto.FirstName;
            customer.LastName = dto.LastName;
            customer.Email = dto.Email;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.DriverLicense = dto.DriverLicense;
        }
    }
}
