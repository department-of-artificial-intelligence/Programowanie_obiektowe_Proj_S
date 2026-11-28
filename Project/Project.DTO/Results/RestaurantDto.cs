using System.Collections.Generic;

namespace Project.Services.DTOs;

public class RestaurantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Adress { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public EmployeeDto Manager { get; set; } = null!;
    public List<EmployeeDto> Employees { get; set; } = new();
    public List<DishDto> Menu { get; set; } = new();
    public StorageDto Storage { get; set; } = null!;
    public int ManagerId => Manager.Id;
    public string ManagerName => $"{Manager.FirstName} {Manager.LastName}";
}
