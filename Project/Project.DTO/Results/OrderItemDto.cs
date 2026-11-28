namespace Project.Services.DTOs;

public class OrderItemDto
{
    public DishDto Dish { get; set; } = null!;
    public int DishId => Dish.Id;
    public string DishName => Dish.Name;
    public int Quantity { get; set; }
    public decimal LineTotal => Quantity * Dish.Price;
}
