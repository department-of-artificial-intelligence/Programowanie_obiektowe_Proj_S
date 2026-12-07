using Project1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IBranchService
    {
        void AddEmployee(Employee employee);
        void RemoveEmployee(Employee employee);
        void AddCar(Car car);
        void RemoveCar(Car car);
    }
}
