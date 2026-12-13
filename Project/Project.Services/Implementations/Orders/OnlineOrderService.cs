using Project.Models.Orders;
using Project.Models.Person;
using Project.Services.Abstractions.Orders;

namespace Project.Services.Implementations.Orders;

public class OnlineOrderService : OrderService, IOnlineOrderService
{
    public OnlineOrderService(IOrderItemService orderItemService)
        : base(orderItemService) { }

    public OnlineOrder Create(OnlineCustomer customer, DateTime? pickupTime = null, DateTime? createdAt = null)
    {
        ValidateOrder(customer);

        var created = createdAt ?? DateTime.Now;
        if (pickupTime.HasValue && pickupTime.Value < created)
            throw new ArgumentException("Godzina odbioru nie może być wcześniejsza niż złożenie zamówienia.", nameof(pickupTime));

        return new OnlineOrder(customer, pickupTime, created);
    }
}
