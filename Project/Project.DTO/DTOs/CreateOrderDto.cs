using System.Collections.Generic;

namespace Project.Services.DTOs;

public class CreateOrderDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}
