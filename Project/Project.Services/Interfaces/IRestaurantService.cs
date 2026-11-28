using Project.Model;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface IRestaurantService
{
    void AddEmployee(Restaurant restaurant, CreateEmployeeDto employee);

    bool RemoveEmployee(Restaurant restaurant, string firstName, string lastName);

    void AddDish(Restaurant restaurant, CreateDishDto dish);

    List<DishDto> GetAvailableDishes(Restaurant restaurant);
}