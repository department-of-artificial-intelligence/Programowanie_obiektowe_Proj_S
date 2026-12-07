using DAL;
using Project1.Model;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class BranchService:IBranchService
    {
        private readonly AppDbContext _dbContext;
        public BranchService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("Null");
            if (_dbContext.Employees.Contains(employee)) throw new Exception("AlreadyAdded");
            _dbContext.Employees.Add(employee);
        }
        public void RemoveEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("Null");
            if (!_dbContext.Employees.Contains(employee)) throw new Exception("NotInTheList");
            _dbContext.Employees.Remove(employee);
        }
        public void AddCar(Car car)
        {
            if (car == null) throw new ArgumentNullException("Null");
            if (_dbContext.Cars.Contains(car)) throw new Exception("AlreadyAdded");
            _dbContext.Cars.Add(car);
        }
        public void RemoveCar(Car car)
        {
            if (car == null) throw new ArgumentNullException("Null");
            if (!_dbContext.Cars.Contains(car)) throw new Exception("NotInTheList");
            _dbContext.Cars.Remove(car);
        }
    }
}
