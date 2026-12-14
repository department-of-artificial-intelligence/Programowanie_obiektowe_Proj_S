using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Customer;
using DAL;
using Microsoft.EntityFrameworkCore;
using Services.Mapping;

namespace Services.Services
{
    public class CustomerService:ICustomerService
    {
        private readonly AppDbContext _dbContext;
        public CustomerService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _dbContext.Customers.ToListAsync();
            return customers.Select(c => c.ToDto()).ToList();
        }
        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _dbContext.Customers.FindAsync(id);
            return customer?.ToDto();
        }
        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            var customer = dto.ToEntity();
            _dbContext.Customers.Add(customer);
            await _dbContext.SaveChangesAsync();
            return customer.ToDto();
        } 
        public async Task UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _dbContext.Customers.FindAsync(id);
            if (customer == null) throw new Exception("Null");
            customer.UpdateEntity(dto);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var customer = await _dbContext.Customers.FindAsync(id);
            if (customer == null) throw new Exception("Null");
            _dbContext.Customers.Remove(customer);
            await _dbContext.SaveChangesAsync();
        }
    }
}
