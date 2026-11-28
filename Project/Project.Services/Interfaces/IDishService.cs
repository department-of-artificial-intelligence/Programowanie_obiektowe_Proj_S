using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface IDishService
{
    void ChangePrice(Dish dish, decimal newPrice);

    void AddIngredient(
        Dish dish,
        CreateDishIngridientDto ingridient);

    decimal CalculateCost(Dish dish);
}