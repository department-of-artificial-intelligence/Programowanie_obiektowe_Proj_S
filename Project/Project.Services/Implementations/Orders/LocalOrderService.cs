using Project.Models.ENUMS;
using Project.Models.Interfaces;
using Project.Models.Orders;
using Project.Models.Person;
using Project.Services.Abstractions.Orders;

namespace Project.Services.Implementations.Orders;

public class LocalOrderService : OrderService, ILocalOrderService
{
    public LocalOrderService(IOrderItemService orderItemService)
        : base(orderItemService) { }

    public LocalOrder Create(Customer customer, Employee takenBy, ServiceType serviceType, DateTime? createdAt = null)
    {
        ValidateOrder(customer);
        ArgumentNullException.ThrowIfNull(takenBy);
        if (takenBy is not IOrderTaker)
            throw new ArgumentException("Zamówienie może przyjąć tylko kelner lub kasjer.", nameof(takenBy));

        return new LocalOrder(customer, takenBy, serviceType, createdAt ?? DateTime.Now);
    }
}
