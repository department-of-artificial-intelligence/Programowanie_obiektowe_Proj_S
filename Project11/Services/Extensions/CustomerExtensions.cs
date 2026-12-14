using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Customer;

namespace Services.Extensions
{
    public static class CustomerExtensions
    {
        public static void Displayinfo(this CustomerDto customer)
        {
            Console.WriteLine($"CustomerInfo:{customer.Id}/{customer.FirstName}/{customer.LastName}/{customer.Email}/{customer.PhoneNumber}/{customer.DriverLicense}");
        }
    }
}
