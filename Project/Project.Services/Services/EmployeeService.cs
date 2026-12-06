

using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class EmployeeService(ApplicationDbContext dbContext) : IEmployeeService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task ChangePosition(int employeeId, string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Position cannot be empty", nameof(role));

            var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == employeeId);
            ArgumentNullException.ThrowIfNull(employee);

            employee.Position = role;
            await _dbContext.SaveChangesAsync();
        }
    }
}
