using Project.Models.Orders;
using Project.Models.Products;

namespace Project.Services.Abstractions.Orders;

public interface IOrderItemService
{
    OrderItem Create(Product product, int counter);
    void IncreaseCounter(OrderItem item, int amount);
}
