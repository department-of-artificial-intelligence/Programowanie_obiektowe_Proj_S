using Project1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTO.Branch;

namespace Services.Interfaces
{
    public interface IBranchService
    {
        Task<List<BranchDto>> GetAllAsync();
        Task<BranchDto> GetByIdAsync(int id);
        Task<BranchDto> CreateAsync(CreateBranchDto dto);
        Task<BranchDto> UpdateAsync(UpdateBranchDto dto);
        Task DeleteAsync(int id);

        Task AddEmployeeToBranchAsync(int branchId, int employeeId);
        Task RemoveEmployeeFromBranchAsync(int branchId, int employeeId);
        Task AddCarToBranchAsync(int branchId, int carId);
        Task RemoveCarFromBranchAsync(int branchId, int carId);
    }
}
