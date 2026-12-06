using Project.Services.DTOs;

namespace Project.Services.Interfaces
{
    public interface IRestaurantService
    {
        Task AddEmployee(
            int restaurantId, CreateEmployeeDto employee);

        Task<bool> RemoveEmployee(
            int restaurantId, string firstName, string lastName);

        Task AddDish(
            int restaurantId, CreateDishDto dish);

        Task<List<DishDto>> GetAvailableDishes(int restaurantId);

        Task<List<DishDto>> GetAllDishes(int restaurantId);
    }
}