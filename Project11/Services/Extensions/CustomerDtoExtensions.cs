using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Customer;

namespace Services.Extensions
{
    public static class CustomerDtoExtensions
    {
        public static void DisplayInfo(this CustomerDto customer)
        {
            //Console.WriteLine("test");
            Console.WriteLine($"ID: {customer.Id} | {customer.FirstName} {customer.LastName} | Phone: {customer.PhoneNumber} | License: {customer.DriverLicense}");
        }
    }
}
