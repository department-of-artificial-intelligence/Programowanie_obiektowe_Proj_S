
using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Services.DTOs;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class RestaurantService(ApplicationDbContext dbContext) : IRestaurantService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task AddEmployee(int restaurantId, CreateEmployeeDto employee)
        {
            ArgumentNullException.ThrowIfNull(employee, nameof(employee));

            var restaurant = await _dbContext.Restaurants
                                .Include(x => x.Employees)
                                .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);

            var employeeMapped = employee.Adapt<Employee>();
            restaurant.Employees.Add(employeeMapped);
            await _dbContext.SaveChangesAsync();
        }

        public async  Task<bool> RemoveEmployee(int restaurantId, string firstName, string lastName)
        {

            var restaurant = await _dbContext.Restaurants
                    .Include(x => x.Employees)
                    .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);

            Employee? employee = restaurant.Employees.Find(x => x.FirstName == firstName && x.LastName == lastName);
            if (employee != null)
            {
                _dbContext.Employees.Remove(employee);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task AddDish(int restaurantId, CreateDishDto dish)
        {
            ArgumentNullException.ThrowIfNull(dish, nameof(dish));

            var restaurant = await _dbContext.Restaurants
                   .Include(x => x.Menu)
                   .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);

            var dishMapped = dish.Adapt<Dish>();
            restaurant.Menu.Add(dishMapped);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<DishDto>> GetAvailableDishes(int restaurantId)
        {
            var restaurant = await _dbContext.Restaurants
                   .Include(x => x.Menu)
                        .ThenInclude(x => x.Ingridients)
                            .ThenInclude(x => x.Ingridient)
                   .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);
            var menuMapped = restaurant.Menu.Where(x => x.IsAvailable).ToList().Adapt<List<DishDto>>();
            return menuMapped;
        }

        public async Task<List<DishDto>> GetAllDishes(int restaurantId)
        {
            var restaurant = await _dbContext.Restaurants
                   .Include(x => x.Menu)
                        .ThenInclude(x => x.Ingridients)
                            .ThenInclude(x => x.Ingridient)
                   .FirstOrDefaultAsync(x => x.Id == restaurantId);
            ArgumentNullException.ThrowIfNull(restaurant);
            var menuMapped = restaurant.Menu.Adapt<List<DishDto>>();
            return menuMapped;
        }
    }
}