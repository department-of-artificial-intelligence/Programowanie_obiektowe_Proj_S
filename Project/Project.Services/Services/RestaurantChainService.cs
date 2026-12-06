
using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class RestaurantChainService(ApplicationDbContext dbContext) : IRestaurantChainService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task AddCity(int restaurantChainId, CreateCityDto city)
        {
            var cityMapped = city.Adapt<City>();
            var foundedRestaurantChain = await _dbContext.RestaurantChains.FindAsync(restaurantChainId);
            ArgumentNullException.ThrowIfNull(foundedRestaurantChain);

            foundedRestaurantChain?.Cities.Add(cityMapped);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<RestaurantDto>?> FindRestaurants(int restaurantChainId, string cityName)
        {
            var foundedRestaurantChain = await _dbContext.RestaurantChains
                                            .Include(x => x.Cities)
                                            .ThenInclude(x => x.Restaurants)
                                            .FirstOrDefaultAsync(x => x.Id == restaurantChainId);
            ArgumentNullException.ThrowIfNull(foundedRestaurantChain);

            City? foundedCity = foundedRestaurantChain?.Cities.FirstOrDefault(city => city.Name == cityName);
     
            if (foundedCity != null)
            {
                var restaurantsMapped = foundedCity.Restaurants.Adapt<List<RestaurantDto>>();
                return restaurantsMapped;
            }
            else
            {
                return null;
            }
        }

        public async Task<List<CityDto>> GetAllCities(int restaurantChainId)
        {

            var foundedRestaurantChain = await _dbContext.RestaurantChains
                                            .Include(x => x.Cities)
                                            .ThenInclude(x => x.Restaurants)
                                            .FirstOrDefaultAsync(x => x.Id == restaurantChainId);
                                            
            ArgumentNullException.ThrowIfNull(foundedRestaurantChain);
            
            var mappedCities = foundedRestaurantChain.Cities.Adapt<List<CityDto>>();
            return mappedCities;
        }
    }
}
