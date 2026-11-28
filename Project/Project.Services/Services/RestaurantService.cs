
using Mapster;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class RestaurantService : IRestaurantService
    {
        public void AddEmployee(Restaurant restaurant, CreateEmployeeDto employee)
        {
            ArgumentNullException.ThrowIfNull(employee, nameof(employee));
            var employeeMapped = employee.Adapt<Employee>();
            restaurant.Employees.Add(employeeMapped);
        }

        public bool RemoveEmployee(Restaurant restaurant, string firstName, string lastName)
        {
            Employee? employee = restaurant.Employees.Find(x => x.FirstName == firstName && x.LastName == lastName);
            if (employee != null)
            {
                restaurant.Employees.Remove(employee);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void AddDish(Restaurant restaurant, CreateDishDto dish)
        {
            ArgumentNullException.ThrowIfNull(dish, nameof(dish));
            var dishMapped = dish.Adapt<Dish>();
            restaurant.Menu.Add(dishMapped);
            
        }

        // TODO!!!
        // CreateOrder(customer, items)
        public List<DishDto> GetAvailableDishes(Restaurant restaurant)
        {
            var menuMapped = restaurant.Menu.Adapt<List<DishDto>>();
            return menuMapped;
        }
    }
}