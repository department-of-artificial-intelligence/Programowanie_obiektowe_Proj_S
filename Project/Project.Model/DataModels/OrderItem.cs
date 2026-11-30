using System;

namespace Project.Model;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int DishId { get; set; }
    public Dish Dish { get; set; } = null!;

    public int Quantity { get; set; }

    public OrderItem() { }

    public OrderItem(Dish dish, int quantity)
    {
        Dish = dish;
        DishId = dish.Id;
        Quantity = quantity;
    }

    public decimal GetLineTotal()
    {
        return Quantity * (Dish?.Price ?? 0m);
    }
}