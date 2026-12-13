using Project.Models.Orders;
using Project.Models.Person;
using Project.Models.Pizzeria;

namespace Project.Services.Abstractions.Pizzeria;

public interface IBranchService
{
    Branch Create(Address address, Manager manager);
    void Hire(Branch branch, Employee employee);
    void Fire(Branch branch, Employee employee);
    void AddOrder(Branch branch, Order order);
    void ChangeManager(Branch branch, Manager newManager);
}
