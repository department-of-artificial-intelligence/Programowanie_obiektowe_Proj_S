
using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class CityService(ApplicationDbContext dbContext) : ICityService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task AddRestaurant(
            int cityId, CreateRestaurantDto restaurant)
        {
            ArgumentNullException.ThrowIfNull(restaurant);

            var foundedCity = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Id == cityId);
            ArgumentNullException.ThrowIfNull(foundedCity);

            var manager = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == restaurant.ManagerId);
            ArgumentNullException.ThrowIfNull(manager);

            var storage = new Storage(restaurant.MaxCapacity);

            var newRestaurant = new Restaurant(
                0,
                restaurant.Name,
                restaurant.Adress,
                restaurant.Phone,
                manager,
                [],
                [],
                storage
            );

            foundedCity.Restaurants.Add(newRestaurant);

            await _dbContext.SaveChangesAsync();
        }
        public async Task RemoveRestaurant(int cityId, int restaurantId)
        {
            var foundedCity = await _dbContext.Cities
                                .Include(x => x.Restaurants)
                                .FirstOrDefaultAsync(x => x.Id == cityId);
            ArgumentNullException.ThrowIfNull(foundedCity);

            var restaurant = await _dbContext.Restaurants
                                .Include(x => x.Employees)
                                .Include(x => x.Menu)
                                    .ThenInclude(x => x.Ingridients)
                                .Include(x => x.Storage)
                                    .ThenInclude(x => x.StockItems)
                                .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);

            if (!foundedCity.Restaurants.Any(x => x.Id == restaurantId))
                throw new InvalidOperationException(
                    "Restaurant does not belong to this city");

            if (await _dbContext.Orders.AnyAsync(x => x.Place.Id == restaurantId))
                throw new InvalidOperationException(
                    "Nie można usunąć restauracji posiadającej zamówienia.");

            restaurant.Manager = null;
            restaurant.ManagerId = null;

            _dbContext.Employees.RemoveRange(restaurant.Employees);

            foreach (var dish in restaurant.Menu)
            {
                _dbContext.DishIngridients.RemoveRange(dish.Ingridients);
            }

            _dbContext.Dishs.RemoveRange(restaurant.Menu);
            _dbContext.StockItems.RemoveRange(restaurant.Storage.StockItems);
            _dbContext.Storages.Remove(restaurant.Storage);
            _dbContext.Restaurants.Remove(restaurant);

            await _dbContext.SaveChangesAsync();
        }
    }
}
