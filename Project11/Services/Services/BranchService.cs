using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Project1.Model;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Branch;
using Services.Mapping;

namespace Services.Services
{
    public class BranchService:IBranchService
    {
        private readonly AppDbContext _dbContext;
        public BranchService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BranchDto>> GetAllAsync()
        {
            var branches = await _dbContext.Branches.AsNoTracking().ToListAsync();
            return branches.Select(b => b.ToDto()).ToList();
        }

        public async Task AddEmployeeToBranchAsync(int branchId, int employeeId)
        {
            var branch = await _dbContext.Branches.Include(b => b.Employees).FirstOrDefaultAsync(b => b.Id == branchId) 
                ?? throw new KeyNotFoundException("NotFound");
            var employee = await _dbContext.Employees.FindAsync(employeeId) 
                ?? throw new KeyNotFoundException("NotFound");
            if (branch.Employees.Any(e => e.Id == employeeId)) throw new Exception("AlreadyAdded");
            branch.Employees.Add(employee);
            await _dbContext.SaveChangesAsync();
        }
        public async Task RemoveEmployeeFromBranchAsync(int branchId, int employeeId)
        {
            var branch = await _dbContext.Branches.Include(b => b.Employees).FirstOrDefaultAsync(b => b.Id == branchId)
                ?? throw new KeyNotFoundException("NotFound");
            var employee = await _dbContext.Employees.FindAsync(employeeId)
                ?? throw new KeyNotFoundException("NotFound");
            if (!branch.Employees.Any(e => e.Id == employeeId)) throw new Exception("NotInTheList");
            branch.Employees.Remove(employee);
            await _dbContext.SaveChangesAsync();
        }
        public async Task AddCarToBranchAsync(int branchId, int carId)
        {
            var branch = await _dbContext.Branches.Include(b => b.Cars).FirstOrDefaultAsync(b => b.Id == branchId)
                ?? throw new KeyNotFoundException("NotFound");
            var car = await _dbContext.Cars.FindAsync(carId)
                ?? throw new KeyNotFoundException("NotFound");
            if (branch.Cars.Any(c => c.Id == carId)) throw new Exception("AlreadyAdded");
            branch.Cars.Add(car);
            await _dbContext.SaveChangesAsync();
        }
        public async Task RemoveCarFromBranchAsync(int branchId, int carId)
        {
            var branch = await _dbContext.Branches.Include(b => b.Cars).FirstOrDefaultAsync(b => b.Id == branchId)
                ?? throw new KeyNotFoundException("NotFound");
            var car = await _dbContext.Cars.FindAsync(carId)
                ?? throw new KeyNotFoundException("NotFound");
            if (!branch.Cars.Any(c => c.Id == carId)) throw new Exception("NotInTheList");
            branch.Cars.Remove(car);
            await _dbContext.SaveChangesAsync();
        }

    }
}
