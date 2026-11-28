namespace Project.Services.DTOs;

public class CreateRestaurantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Adress { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int ManagerId { get; set; }
    public decimal MaxCapacity { get; set; }
}
