using Project.Services.DTOs;

namespace Project.Services.Interfaces
{
    public interface IDishService
    {
        Task ChangePrice(int dishId, decimal price);

        Task AddIngredient(
            int dishId, CreateDishIngridientDto ingridient);

        Task<decimal> CalculateCost(int dishId);
    }
}