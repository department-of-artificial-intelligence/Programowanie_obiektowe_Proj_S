
using Mapster;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class RestaurantChainService : IRestaurantChainService
    {
        public void AddCity(RestaurantChain restaurantChain, CreateCityDto city)
        {
            var cityMapped = city.Adapt<City>();
            restaurantChain.Cities.Add(cityMapped);
        }

        public List<RestaurantDto>? FindRestaurants(RestaurantChain restaurantChain, string cityName)
        {
            City? foundedCity = restaurantChain.Cities.Find(city => city.Name == cityName);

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

        public List<CityDto> GetAllCities(RestaurantChain restaurantChain)
        {
            ArgumentNullException.ThrowIfNull(restaurantChain);

            var mappedCities = restaurantChain.Cities.Adapt<List<CityDto>>();
            return mappedCities;
        }
    }
}
