using Project.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services.Interfaces
{
    public interface ICustomerService
    { 
       Task AddCustomer(CreateCustomerDto customer);
    }
}
