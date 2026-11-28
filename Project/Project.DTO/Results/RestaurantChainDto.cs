using System.Collections.Generic;

namespace Project.Services.DTOs;

public class RestaurantChainDto
{
    public string Name { get; set; } = string.Empty;
    public List<CityDto> Cities { get; set; } = new();
}
