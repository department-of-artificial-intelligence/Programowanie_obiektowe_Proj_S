using Exchange.DAL;
using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;
using Exchange.Services.Interfaces;
using Exchange.Services.Mapping;
using Microsoft.EntityFrameworkCore;


namespace Exchange.Services;

public class NetworkService : INetworkService {
    private readonly AppDbContext _context;
    public NetworkService(AppDbContext context) => _context = context;

    public List<BranchDto> GetBranches() =>
        _context.Branches
        .OrderBy(b => b.Id)
        .ToList()
        .Select(b => b.ToDto())
        .ToList();

    public List<EmployeeDto> GetAdministrators() =>
        _context.Employees
            .OfType<NetworkAdmin>()
            .OrderBy(e => e.Id)
            .ToList()
            .Select(e => e.ToDto())
            .ToList();

    public List<EmployeeDto> GetEmployees(int branchId){
        if (!_context.Branches.Any(b => b.Id == branchId))
            throw new InvalidOperationException($"Nie znaleziono oddziału o ID {branchId}");

        return _context.Employees
            .Include(e => e.Branch)
            .Where(e => e.Branch!.Id == branchId)
            .OrderBy(e => e.Id)
            .ToList()
            .Select(e => e.ToDto())
            .ToList();
    }

    public EmployeeDto GetEmployee(int employeeId) => FindEmployee(employeeId).ToDto();

    public BranchDto AddBranch(int aId, CreateBranchDto dto) {
        ArgumentNullException.ThrowIfNull(dto);
        var a = FindEmployee(aId);

        if (!a.CanManageBranches)
            throw new InvalidOperationException("Brak uprawnień do zarządzania oddziałami.");
        if (string.IsNullOrWhiteSpace(dto.Address) || string.IsNullOrWhiteSpace(dto.City))
            throw new ArgumentException("Adres i miasto nie mogą być puste.");

        var branch = new Branch {
            Address = dto.Address.Trim(),
            City = dto.City.Trim(),
            Network = _context.Networks.OrderBy(n => n.Id).FirstOrDefault() ?? throw new InvalidOperationException("Brak sieci kantoów w bazie")
        };
        _context.Branches.Add(branch);
        _context.SaveChanges();
        return branch.ToDto();
    }

    public EmployeeDto AddEmployee(int aId, CreateEmployeeDto dto) {
        ArgumentNullException.ThrowIfNull(dto);
        var a = FindEmployee(aId);

        if (!a.CanManageEmployees)
            throw new InvalidOperationException("Brak uprawnień do zarządzania pracownikami.");
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("Imię i nazwisko nie mogą być puste.");

        var branch = _context.Branches.SingleOrDefault(b => b.Id == dto.BranchId)
            ?? throw new InvalidOperationException($"Nie znaleziono oddziału o ID {dto.BranchId}");

        if (!a.CanManageBranches && a.Branch!.Id != branch.Id)
            throw new InvalidOperationException("Kierownik może dodawać pracowników tylko do swojego oddziału.");

        Employee employee = dto.Role switch {
            EmployeeRole.Cashier => new Cashier(),
            EmployeeRole.BranchManager => new BranchManager(),
            _ => throw new ArgumentException("Do oddziału można dodać tylko kasjera albo kierownika.")
        };

        employee.FirstName = dto.FirstName.Trim();
        employee.LastName = dto.LastName.Trim();
        employee.Email = dto.Email.Trim();
        employee.Branch = branch;

        _context.Employees.Add(employee);
        _context.SaveChanges();
        return employee.ToDto();
    }

    private Employee FindEmployee(int employeeId) =>
        _context.Employees.Include(e => e.Branch).SingleOrDefault(e => e.Id == employeeId)
        ?? throw new InvalidOperationException($"Nie znaleziono pracownika o ID {employeeId}");
}
