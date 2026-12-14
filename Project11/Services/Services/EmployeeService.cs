using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Employee;
using DAL;
using Microsoft.EntityFrameworkCore;
using Services.Mapping;

namespace Services.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly AppDbContext _dbContext;
        public EmployeeService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees = await _dbContext.Employees.ToListAsync();
            return employees.Select(e => e.ToDto()).ToList();
        }
        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            return employee?.ToDto();
        }
        public async Task<List<EmployeeDto>> GetByBranchIdAsync(int branchId)
        {
            var employees = await _dbContext.Employees.Where(e => e.BranchId == branchId).ToListAsync();
            return employees.Select(e => e.ToDto()).ToList();
        }
        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
        {
            var employee = dto.ToEntity();
            _dbContext.Employees.Add(employee);
            await _dbContext.SaveChangesAsync();
            return employee.ToDto();
        }
        public async Task UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            if (employee == null) throw new Exception("Null");
            employee.UpdateEntity(dto);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            if (employee == null) throw new Exception("Null");
            _dbContext.Employees.Remove(employee);
            await _dbContext.SaveChangesAsync();
        }
    }
}
