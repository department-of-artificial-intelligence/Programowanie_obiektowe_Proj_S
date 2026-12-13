using Project.Models.ENUMS;
using Project.Models.Orders;
using Project.Models.Person;

namespace Project.Services.Abstractions.Orders;

public interface ILocalOrderService : IOrderService
{
    LocalOrder Create(Customer customer, Employee takenBy, ServiceType serviceType, DateTime? createdAt = null);
}
