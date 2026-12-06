using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;


namespace Project.Services.Services
{
    public class DishService(ApplicationDbContext dbContext) : IDishService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task ChangePrice(int dishId, decimal price)
        {
            var dish = await _dbContext.Dishs.FirstOrDefaultAsync(x => x.Id == dishId);
            ArgumentNullException.ThrowIfNull(dish);

            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "must be > 0");
            dish.Price = price;
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddIngredient(int dishId, CreateDishIngridientDto ingridient)
        {

            ArgumentNullException.ThrowIfNull(ingridient, nameof(ingridient));

            var dish = await _dbContext.Dishs
                            .Include(x => x.Ingridients)
                            .FirstOrDefaultAsync(x => x.Id == dishId);
            ArgumentNullException.ThrowIfNull(dish);

            var foundedIngridient = await _dbContext.Ingridients
                .FirstOrDefaultAsync(x => x.Id == ingridient.IngridientId);
            ArgumentNullException.ThrowIfNull(foundedIngridient);

            if (ingridient.Quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(ingridient.Quantity), "must be > 0");

            var dishIngridient = new DishIngridient
            {
                Ingridient = foundedIngridient,
                Quantity = ingridient.Quantity
            };

            dish.Ingridients.Add(dishIngridient);

            await _dbContext.SaveChangesAsync();
        }
        public async Task<decimal> CalculateCost(int dishId)
        {
            var dish = await _dbContext.Dishs
                            .Include(x => x.Ingridients)
                                .ThenInclude(x => x.Ingridient)
                            .FirstOrDefaultAsync(x => x.Id == dishId);
            ArgumentNullException.ThrowIfNull(dish);

            return dish.Ingridients.Sum(i => i.Ingridient.UnitPrice * i.Quantity);
        }
    }
}
