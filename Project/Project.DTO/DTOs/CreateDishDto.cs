using System.Collections.Generic;

namespace Project.Services.DTOs;

public class CreateDishDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PortionSize { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public List<CreateDishIngridientDto> Ingridients { get; set; } = new();
}
