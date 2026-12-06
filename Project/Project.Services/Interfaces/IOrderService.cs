using Project.Services.DTOs;

namespace Project.Services.Interfaces
{
    public interface IOrderService
    {
        Task<decimal> ProcessOrder(int orderId);

        Task Cancel(int orderId);

        Task AddItem(int orderId, DishDto dish, int quantity);

        Task RemoveItem(int orderId, int dishId);

        Task<decimal> CalculateTotal(int orderId);
    }
}