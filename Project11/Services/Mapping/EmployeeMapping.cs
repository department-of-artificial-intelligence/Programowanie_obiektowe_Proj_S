using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Project1.Model;
using Services.DTO.Employee;

namespace Services.Mapping
{
    public static class EmployeeMapping
    {
        public static EmployeeDto ToDto(this Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                EmployeeNumber = employee.EmployeeNumber,
                Position = employee.Position,
                HireDate = employee.HireDate,
                Salary = employee.Salary,
                BranchId = employee.BranchId,
            };
        }
        public static Employee ToEntity(this CreateEmployeeDto dto)
        {
            return new Employee(dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber, dto.EmployeeNumber, dto.Position, dto.HireDate, dto.Salary, dto.BranchId);
        }
        public static void UpdateEntity(this Employee employee, UpdateEmployeeDto dto)
        {
            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.PhoneNumber = dto.PhoneNumber;
            employee.EmployeeNumber = dto.EmployeeNumber;
            employee.Position = dto.Position;
            employee.HireDate = dto.HireDate;
            employee.Salary = dto.Salary;
            employee.BranchId = dto.BranchId;
        }
    }
}
