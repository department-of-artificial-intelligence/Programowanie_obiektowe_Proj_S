
using Project.Model;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface ICityService
{
    void AddRestaurant(City city, CreateRestaurantDto restaurant);
    void RemoveRestaurant(City city, int id);
}