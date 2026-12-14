using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Employee;

namespace Services.Extensions
{
    public static class EmployeeDtoExtensions
    {
        public static void DisplayInfo(this EmployeeDto employee)
        {
            Console.WriteLine($"ID: {employee.Id} | {employee.FirstName} {employee.LastName} | Position: {employee.Position} | Salary: {employee.Salary} | Branch ID: {employee.BranchId}");
        }
    }
}
