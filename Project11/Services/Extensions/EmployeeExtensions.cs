using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Employee;

namespace Services.Extensions
{
    public static class EmployeeExtensions
    {
        public static void DisplayInfo(this EmployeeDto employee)
        {
            Console.WriteLine($"EmployeeInfo:{employee.Id}/{employee.EmployeeNumber}/{employee.FirstName}/{employee.LastName}/{employee.Email}/{employee.PhoneNumber}" +
                $"/{employee.Position}/{employee.HireDate}/{employee.Salary}/{employee.BranchId}");
        }
    }
}
