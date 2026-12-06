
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

            var foundedRestaurant = foundedCity.Restaurants.FirstOrDefault(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(foundedRestaurant);

            _dbContext.Restaurants.Remove(foundedRestaurant);
            await _dbContext.SaveChangesAsync();
        }
    }
}
