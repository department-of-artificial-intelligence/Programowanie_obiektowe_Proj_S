using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Products;

namespace Project.Services.Abstractions.Orders;

public interface IOrderService
{
    void ValidateOrder(Customer customer);
    void AddItem(Order order, Product product, int counter = 1);
    void StartProduction(Order order);
    void Ready(Order order);
    void PickedUp(Order order);
    void Cancel(Order order);
}
