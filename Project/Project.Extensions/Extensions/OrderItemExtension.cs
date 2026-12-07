using Project.Model;

namespace Project.Extensions.Extensions;

public static class OrderItemExtensions
{
    public static decimal GetLineTotal(this OrderItem item)
    {
        return item.Quantity * (item.Dish?.Price ?? 0m);
    }
}