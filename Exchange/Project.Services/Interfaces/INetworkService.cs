using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;

namespace Exchange.Services.Interfaces;

public interface INetworkService {
    List<BranchDto> GetBranches();
    List<EmployeeDto> GetAdministrators();
    List<EmployeeDto> GetEmployees(int branchId);
    EmployeeDto GetEmployee(int employeeId);
    BranchDto AddBranch(int aId, CreateBranchDto dto);
    EmployeeDto AddEmployee(int aId, CreateEmployeeDto dto);
}
