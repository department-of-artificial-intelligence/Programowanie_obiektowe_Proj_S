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
        public void AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("Null");

        }
    }
}
