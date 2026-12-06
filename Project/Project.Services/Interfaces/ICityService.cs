using Project.Services.DTOs;

namespace Project.Services.Interfaces
{
    public interface ICityService
    {
        Task AddRestaurant(int cityId, CreateRestaurantDto restaurant);

        Task RemoveRestaurant(int cityId, int restaurantId);
    }
}