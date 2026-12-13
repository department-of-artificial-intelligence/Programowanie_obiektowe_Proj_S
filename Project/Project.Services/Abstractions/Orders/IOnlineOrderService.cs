using Project.Models.Orders;
using Project.Models.Person;

namespace Project.Services.Abstractions.Orders;

public interface IOnlineOrderService : IOrderService
{
    OnlineOrder Create(OnlineCustomer customer, DateTime? pickupTime = null, DateTime? createdAt = null);
}
