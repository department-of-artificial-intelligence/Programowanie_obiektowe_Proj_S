
using Mapster;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class CityService : ICityService
    {
        public void AddRestaurant(City city, CreateRestaurantDto restaurant)
        {
            ArgumentNullException.ThrowIfNull(restaurant);
            var restaurantMapped = restaurant.Adapt<Restaurant>();
            city.Restaurants.Add(restaurantMapped);
        }
        public void RemoveRestaurant(City city, int id)
        {
            Restaurant? founded = city.Restaurants.Find(x => x.Id == id);
            if (founded == null)
                throw new ArgumentException("No restaruants with this id");
            city.Restaurants.Remove(founded);
        }
    }
}
