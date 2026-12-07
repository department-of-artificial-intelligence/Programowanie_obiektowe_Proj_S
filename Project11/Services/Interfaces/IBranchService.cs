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
        Task AddEmployeeToBranchAsync(int branchId, int employeeId);
        Task RemoveEmployeeFromBranchAsync(int branchId, int employeeId);
        Task AddCarToBranchAsync(int branchId, int carId);
        Task RemoveCarFromBranchAsync(int branchId, int carId);
    }
}
