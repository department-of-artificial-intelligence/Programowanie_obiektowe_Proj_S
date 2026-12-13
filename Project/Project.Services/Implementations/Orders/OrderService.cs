using Project.Models.ENUMS;
using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Products;
using Project.Services.Abstractions.Orders;

namespace Project.Services.Implementations.Orders;

public abstract class OrderService : IOrderService
{
    private readonly IOrderItemService _orderItemService;

    protected OrderService(IOrderItemService orderItemService)
    {
        _orderItemService = orderItemService;
    }

    public void ValidateOrder(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
    }

    public void AddItem(Order order, Product product, int counter = 1)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(product);
        if (order.Status != OrderStatus.Placed)
            throw new InvalidOperationException("Pozycje można dodawać tylko do nowego zamówienia.");

        if (product is not CustomizedPizza)
        {
            var existing = order.Items.FirstOrDefault(i => i.Product == product);
            if (existing != null)
            {
                _orderItemService.IncreaseCounter(existing, counter);
                return;
            }
        }
        order.Items.Add(_orderItemService.Create(product, counter));
    }

    private static void ChangeStatus(Order order, OrderStatus expected, OrderStatus next)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Status != expected)
            throw new InvalidOperationException($"Nie można przejść do {next} ze statusu {order.Status}.");
        order.Status = next;
    }

    public void StartProduction(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Items.Count == 0)
            throw new InvalidOperationException("Nie można rozpocząć produkcji pustego zamówienia.");
        ChangeStatus(order, OrderStatus.Placed, OrderStatus.InProduction);
    }

    public void Ready(Order order) => ChangeStatus(order, OrderStatus.InProduction, OrderStatus.Ready);

    public void PickedUp(Order order) => ChangeStatus(order, OrderStatus.Ready, OrderStatus.PickedUp);

    public void Cancel(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Status != OrderStatus.Placed && order.Status != OrderStatus.InProduction)
            throw new InvalidOperationException($"Nie można anulować zamówienia w statusie {order.Status}.");
        order.Status = OrderStatus.Cancelled;
    }
}
