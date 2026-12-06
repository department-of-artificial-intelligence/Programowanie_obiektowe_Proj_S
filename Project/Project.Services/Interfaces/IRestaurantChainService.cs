using Project.Services.DTOs;

public interface IRestaurantChainService
{
    Task AddCity(
        int restaurantChainId, CreateCityDto city);

    Task<List<RestaurantDto>?> FindRestaurants(
        int restaurantChainId, string cityName);

    Task<List<CityDto>> GetAllCities(
        int restaurantChainId);
}