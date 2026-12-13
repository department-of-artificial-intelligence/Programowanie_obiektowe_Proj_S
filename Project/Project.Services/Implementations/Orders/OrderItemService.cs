using Project.Models.Orders;
using Project.Models.Products;
using Project.Services.Abstractions.Orders;

namespace Project.Services.Implementations.Orders;

public class OrderItemService : IOrderItemService
{
    public OrderItem Create(Product product, int counter)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (counter <= 0)
            throw new ArgumentOutOfRangeException(nameof(counter), "Ilość musi być większa od 0.");

        return new OrderItem(product, counter);
    }

    public void IncreaseCounter(OrderItem item, int amount)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Ilość musi być większa od 0.");

        item.Counter += amount;
    }
}
