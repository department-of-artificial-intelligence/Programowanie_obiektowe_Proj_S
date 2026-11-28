
using Project.Model;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface IRestaurantChainService
{
    void AddCity(RestaurantChain restaurantChain, CreateCityDto city);

    List<RestaurantDto>? FindRestaurants(
        RestaurantChain restaurantChain,
        string cityName);

    List<CityDto> GetAllCities(RestaurantChain restaurantChain);
}