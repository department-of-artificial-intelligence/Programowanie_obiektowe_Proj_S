using System.Collections.Generic;

namespace Project.Services.DTOs;

public class CityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<RestaurantDto> Restaurants { get; set; } = new();
    public int RestaurantCount => Restaurants.Count;
}
